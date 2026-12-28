using HiveLog.Core.Rules;
using HiveLog.Core.Services;

namespace HiveLog.Tests;

public class BackupTests : TestDatabase
{
    private BackupService Backup => new(Database);
    private string FilePath => Path.Combine(Folder, "backup.json");

    [Theory]
    [InlineData(1, 1)]
    [InlineData(3, 1)]
    [InlineData(8, 20)]
    [InlineData(12, 31)]
    public async Task Sample_data_is_valid_on_every_day_of_the_year(int month, int day)
    {
        // ReplaceAll checks all rules against the real date, so only past dates can be tried here.
        var date = new DateOnly(Today.Year - 1, month, day);
        await Backup.ReplaceAllAsync(SampleData.Create(date));
    }

    [Fact]
    public async Task Export_and_import_bring_back_exactly_the_same_data()
    {
        await Backup.ReplaceAllAsync(SampleData.Create(Today));
        await Backup.ExportAsync(FilePath);
        var before = WithoutChangingParts(await File.ReadAllTextAsync(FilePath));
        Assert.Contains("Šar Foothills", before); // Readable, not \u0160.

        await Backup.ReplaceAllAsync([]);
        Assert.Equal(13, await Backup.ImportAsync(FilePath));

        await Backup.ExportAsync(FilePath);
        Assert.Equal(before, WithoutChangingParts(await File.ReadAllTextAsync(FilePath)));
    }

    /// <summary>Ids and the time of the export are allowed to differ.</summary>
    private static string WithoutChangingParts(string json) => string.Join('\n', json.Split('\n')
        .Where(line => !line.Contains("Id\":") && !line.Contains("\"CreatedAt\"")));

    [Theory]
    [InlineData("")]
    [InlineData("this is not json")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("""{ "Version": 99, "Apiaries": [] }""")]
    [InlineData("""{ "Version": 1, "Apiaries": null }""")]
    [InlineData("""{ "Version": 1, "Apiaries": [ { "Name": null } ] }""")]
    [InlineData("""{ "Version": 1, "Apiaries": [ { "Name": "" } ] }""")]
    [InlineData("""{ "Version": 1, "Apiaries": [ { "Name": "A" }, { "Name": "a" } ] }""")]
    [InlineData("""{ "Version": 1, "Apiaries": [ { "Name": "A", "Hives": [ { "Code": "1", "Type": "Castle" } ] } ] }""")]
    [InlineData("""{ "Version": 1, "Apiaries": [ null ] }""")]
    [InlineData("""{ "Version": 1, "Apiaries": [ { "Name": "A", "Hives": [ null ] } ] }""")]
    [InlineData("""{ "Version": 1, "Apiaries": [ { "Name": "A", "Hives": [ { "Code": "1", "Harvests": [ null ] } ] } ] }""")]
    public async Task Wrong_file_is_refused_and_changes_nothing(string content)
    {
        await AddApiaryAsync("Keep me");
        await File.WriteAllTextAsync(FilePath, content);

        await Assert.ThrowsAsync<InvalidInputException>(() => Backup.ImportAsync(FilePath));

        var row = Assert.Single(await new ApiaryService(Database).GetRowsAsync());
        Assert.Equal("Keep me", row.Name);
    }

    [Fact]
    public async Task Damaged_database_is_kept_under_another_name()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        await File.WriteAllTextAsync(Database.FilePath, "This is not a database, just some long enough text to look like one.");
        await Assert.ThrowsAsync<Microsoft.Data.Sqlite.SqliteException>(Database.InitializeAsync);

        var savedAs = Database.SetAsideDamagedFile();
        await Database.InitializeAsync();

        Assert.True(File.Exists(savedAs));
        Assert.Empty(await new ApiaryService(Database).GetRowsAsync());
    }

    [Fact]
    public void Damaged_settings_fall_back_to_defaults()
    {
        var path = Path.Combine(Folder, "settings.json");
        var settings = new SettingsService(path);
        Assert.False(settings.Load().DarkTheme);

        settings.Save(new AppSettings { DarkTheme = true });
        Assert.True(settings.Load().DarkTheme);

        File.WriteAllText(path, "{ broken");
        Assert.False(settings.Load().DarkTheme);
    }
}
