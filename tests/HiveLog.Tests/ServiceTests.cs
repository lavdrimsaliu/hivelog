using HiveLog.Core.Models;
using HiveLog.Core.Rules;
using HiveLog.Core.Services;

namespace HiveLog.Tests;

public class ServiceTests : TestDatabase
{
    private ApiaryService Apiaries => new(Database);
    private HiveService Hives => new(Database);
    private RecordService<Inspection> Inspections => new(Database);
    private HarvestService Harvests => new(Database);
    private TreatmentService Treatments => new(Database);

    [Fact]
    public async Task Hive_can_be_added_read_updated_and_deleted()
    {
        var apiary = await AddApiaryAsync();
        var hive = await AddHiveAsync(apiary.Id);

        var stored = await Hives.FindAsync(hive.Id);
        Assert.Equal("G-01", stored!.Code);

        stored.Status = HiveStatus.Sold;
        await Hives.SaveAsync(stored);
        Assert.Equal(HiveStatus.Sold, (await Hives.FindAsync(hive.Id))!.Status);

        await Hives.DeleteAsync(hive.Id);
        Assert.Null(await Hives.FindAsync(hive.Id));
    }

    [Fact]
    public async Task Deleting_an_apiary_also_deletes_its_hives_and_records()
    {
        var apiary = await AddApiaryAsync();
        var hive = await AddHiveAsync(apiary.Id);
        await Inspections.SaveAsync(new Inspection { HiveId = hive.Id, Date = Today, FramesOfBees = 8 });

        await Apiaries.DeleteAsync(apiary.Id);

        Assert.Null(await Hives.FindAsync(hive.Id));
        Assert.Empty(await Inspections.GetForHiveAsync(hive.Id));
    }

    [Fact]
    public async Task Deleting_something_that_is_already_gone_does_nothing() => await Hives.DeleteAsync(12345);

    [Theory]
    [InlineData("G-01")]
    [InlineData("g-01")]
    public async Task Hive_code_must_be_unique(string code)
    {
        var apiary = await AddApiaryAsync();
        await AddHiveAsync(apiary.Id);

        var error = await Assert.ThrowsAsync<InvalidInputException>(() => Hives.SaveAsync(NewHive(apiary.Id, code)));
        Assert.Equal(nameof(Hive.Code), Assert.Single(error.Errors).Field);
    }

    [Fact]
    public async Task Apiary_name_ignores_case_for_letters_outside_the_English_alphabet()
    {
        await AddApiaryAsync("Šar");
        await Assert.ThrowsAsync<InvalidInputException>(() => AddApiaryAsync("ŠAR"));
    }

    [Fact]
    public async Task All_input_problems_are_reported_together()
    {
        var hive = new Hive { Code = " ", QueenYear = Today.Year + 1, InstalledOn = Today.AddDays(1) };
        var error = await Assert.ThrowsAsync<InvalidInputException>(() => Hives.SaveAsync(hive));
        Assert.Equal([nameof(Hive.Code), nameof(Hive.QueenYear), nameof(Hive.InstalledOn)], error.Errors.Select(e => e.Field));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(91)]
    public async Task Impossible_latitude_is_rejected(double latitude)
    {
        var apiary = new Apiary { Name = "Nowhere", Latitude = latitude };
        await Assert.ThrowsAsync<InvalidInputException>(() => Apiaries.SaveAsync(apiary));
    }

    [Theory]
    [InlineData(-1, true)]  // The day before the treatment.
    [InlineData(0, false)]
    [InlineData(20, false)] // The last day of the 21 day waiting time.
    [InlineData(21, true)]
    public async Task Harvest_is_blocked_during_the_waiting_time(int daysAfterTreatment, bool allowed)
    {
        var hive = await AddHiveAsync((await AddApiaryAsync()).Id);
        var treatedOn = Today.AddDays(-100);
        await Treatments.SaveAsync(new Treatment { HiveId = hive.Id, Date = treatedOn, Product = "Formic acid", WithdrawalDays = 21 });

        var harvest = new Harvest { HiveId = hive.Id, Date = treatedOn.AddDays(daysAfterTreatment), Kilograms = 5 };
        var error = await Record.ExceptionAsync(() => Harvests.SaveAsync(harvest));
        Assert.Equal(allowed, error is null);
    }

    [Fact]
    public async Task Treatment_cannot_be_entered_before_an_existing_harvest_in_its_waiting_time()
    {
        var hive = await AddHiveAsync((await AddApiaryAsync()).Id);
        await Harvests.SaveAsync(new Harvest { HiveId = hive.Id, Date = Today.AddDays(-10), Kilograms = 5 });

        var treatment = new Treatment { HiveId = hive.Id, Date = Today.AddDays(-15), Product = "Formic acid", WithdrawalDays = 21 };
        await Assert.ThrowsAsync<InvalidInputException>(() => Treatments.SaveAsync(treatment));
    }

    [Fact]
    public async Task Record_cannot_be_older_than_the_hive_and_hive_cannot_be_newer_than_its_records()
    {
        var hive = await AddHiveAsync((await AddApiaryAsync()).Id);
        var tooEarly = new Inspection { HiveId = hive.Id, Date = hive.InstalledOn.AddDays(-1) };
        await Assert.ThrowsAsync<InvalidInputException>(() => Inspections.SaveAsync(tooEarly));

        await Inspections.SaveAsync(new Inspection { HiveId = hive.Id, Date = hive.InstalledOn });
        hive.InstalledOn = hive.InstalledOn.AddDays(1);
        await Assert.ThrowsAsync<InvalidInputException>(() => Hives.SaveAsync(hive));
    }

    [Fact]
    public async Task Search_combines_text_apiary_status_and_attention_filters()
    {
        var garden = await AddApiaryAsync("Garden");
        var forest = await AddApiaryAsync("Šuma");
        await AddHiveAsync(garden.Id, "G-01");
        await AddHiveAsync(garden.Id, "G-02");
        var fresh = await AddHiveAsync(forest.Id, "F-01");
        await Inspections.SaveAsync(new Inspection { HiveId = fresh.Id, Date = Today, FramesOfBees = 9, QueenSeen = true });

        async Task<string> Search(HiveFilter filter) =>
            string.Join(",", (await Hives.SearchAsync(filter)).Select(row => row.Code));

        Assert.Equal("F-01,G-01,G-02", await Search(new HiveFilter()));
        Assert.Equal("G-02", await Search(new HiveFilter(Text: " g-02 ")));
        Assert.Equal("F-01", await Search(new HiveFilter(Text: "šUMA")));
        Assert.Equal("F-01", await Search(new HiveFilter(ApiaryId: forest.Id)));
        Assert.Equal("", await Search(new HiveFilter(Status: HiveStatus.Lost)));
        Assert.Equal("G-01,G-02", await Search(new HiveFilter(OnlyNeedingAttention: true))); // Never inspected.
        Assert.Equal("", await Search(new HiveFilter(Text: "%")));
    }
}
