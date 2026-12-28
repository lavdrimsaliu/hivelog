using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using HiveLog.Core.Data;
using HiveLog.Core.Models;
using HiveLog.Core.Rules;
using Microsoft.EntityFrameworkCore;

namespace HiveLog.Core.Services;

/// <summary>The content of a backup file: all apiaries with their hives and records inside.</summary>
public class BackupFile
{
    public const int CurrentVersion = 1;

    public int Version { get; set; } = CurrentVersion;
    public DateTime CreatedAt { get; set; }
    public required List<Apiary> Apiaries { get; set; }
}

/// <summary>Exports all data to a JSON file and imports it again.</summary>
public class BackupService(Database database)
{
    private const int MaxErrorsShown = 5;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All), // Writes Š instead of \u0160.
        IgnoreReadOnlyProperties = true,     // Calculated values are not stored.
        RespectNullableAnnotations = true,   // "Name": null is reported as an error on import.
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task ExportAsync(string path)
    {
        var apiaries = await database.RunAsync(LoadEverything);
        var backup = new BackupFile { CreatedAt = DateTime.Now, Apiaries = apiaries };
        await Task.Run(() => SafeFile.WriteAllText(path, JsonSerializer.Serialize(backup, JsonOptions)));
    }

    /// <summary>
    /// Replaces all data with the content of the file. The file is checked completely first,
    /// and a wrong file changes nothing. Returns the number of imported hives.
    /// </summary>
    /// <exception cref="InvalidInputException">The file is not a valid HiveLog backup.</exception>
    public async Task<int> ImportAsync(string path)
    {
        var backup = await Task.Run(() => Read(path));
        if (backup.Version != BackupFile.CurrentVersion)
            throw new InvalidInputException($"This backup has version {backup.Version}, which this app cannot read.");

        if (HasEmptyEntries(backup.Apiaries))
            throw new InvalidInputException("This backup file is damaged: it contains empty entries.");

        await ReplaceAllAsync(backup.Apiaries);
        return backup.Apiaries.Sum(a => a.Hives.Count);
    }

    /// <summary>Deletes the current data and stores the given apiaries, all or nothing.</summary>
    public async Task ReplaceAllAsync(List<Apiary> apiaries)
    {
        var errors = Check(apiaries, DateOnly.FromDateTime(DateTime.Today)).Take(MaxErrorsShown).ToList();
        if (errors.Count > 0)
            throw new InvalidInputException(errors);

        ForgetOldIds(apiaries);
        await database.RunAsync(db =>
        {
            using var transaction = db.Database.BeginTransaction();
            db.Apiaries.ExecuteDelete(); // Hives and records follow by cascade delete.
            db.Apiaries.AddRange(apiaries);
            db.SaveChanges();
            transaction.Commit();
        });
    }

    private static List<Apiary> LoadEverything(HiveLogContext db) => db.Apiaries
        .Include(a => a.Hives).ThenInclude(h => h.Inspections)
        .Include(a => a.Hives).ThenInclude(h => h.Harvests)
        .Include(a => a.Hives).ThenInclude(h => h.Treatments)
        .AsSplitQuery()
        .ToList();

    private static BackupFile Read(string path)
    {
        try
        {
            return JsonSerializer.Deserialize<BackupFile>(File.ReadAllText(path), JsonOptions)
                ?? throw new InvalidInputException("The file is empty.");
        }
        catch (JsonException ex)
        {
            throw new InvalidInputException($"This is not a valid HiveLog backup file. {ex.Message}");
        }
    }

    /// <summary>JSON allows "null" inside a list, even when the C# type does not.</summary>
    private static bool HasEmptyEntries(List<Apiary> apiaries) => apiaries.Any(apiary =>
        apiary is null || apiary.Hives.Any(hive =>
            hive is null || hive.AllRecords().Any(record => record is null)));

    /// <summary>Applies the same rules as normal saving to everything in the file.</summary>
    private static IEnumerable<ValidationError> Check(List<Apiary> apiaries, DateOnly today)
    {
        foreach (var name in FindDuplicates(apiaries.Select(a => a.Name)))
            yield return new("", $"The apiary \"{name}\" appears more than once.");

        foreach (var code in FindDuplicates(apiaries.SelectMany(a => a.Hives).Select(h => h.Code)))
            yield return new("", $"The hive code \"{code}\" appears more than once.");

        foreach (var apiary in apiaries)
        {
            foreach (var error in apiary.Validate(today))
                yield return new("", $"Apiary \"{apiary.Name}\": {error.Message}");

            foreach (var hive in apiary.Hives)
                foreach (var error in Check(hive, today))
                    yield return new("", $"Hive \"{hive.Code}\": {error.Message}");
        }
    }

    private static IEnumerable<ValidationError> Check(Hive hive, DateOnly today)
    {
        var ownErrors = hive.Validate(today);
        var recordErrors = hive.AllRecords().SelectMany(r => r.Validate(today));
        var dateErrors = hive.AllRecords().Select(r => RecordRules.CheckHiveExistedThen(r, hive));
        var waitingTimeErrors =
            from harvest in hive.Harvests
            from treatment in hive.Treatments
            select RecordRules.CheckWaitingTime(harvest, treatment);

        return ownErrors.Concat(recordErrors)
            .Concat(dateErrors.Concat(waitingTimeErrors).OfType<ValidationError>());
    }

    private static IEnumerable<string> FindDuplicates(IEnumerable<string> values) => values
        .GroupBy(value => value, StringComparer.CurrentCultureIgnoreCase)
        .Where(group => group.Count() > 1)
        .Select(group => group.Key);

    /// <summary>Ids in the file belong to another database. With Id 0, SQLite gives out new ones.</summary>
    private static void ForgetOldIds(List<Apiary> apiaries)
    {
        foreach (var apiary in apiaries)
        {
            apiary.Id = 0;
            foreach (var hive in apiary.Hives)
            {
                hive.Id = 0;
                hive.ApiaryId = 0;
                foreach (var record in hive.AllRecords())
                {
                    record.Id = 0;
                    record.HiveId = 0;
                }
            }
        }
    }
}
