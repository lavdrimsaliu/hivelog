using HiveLog.Core.Data;
using HiveLog.Core.Dtos;
using HiveLog.Core.Models;
using HiveLog.Core.Rules;
using Microsoft.EntityFrameworkCore;

namespace HiveLog.Core.Services;

/// <summary>What the user chose above the hive table. Empty values mean "do not filter".</summary>
public record HiveFilter(string Text = "", int? ApiaryId = null, HiveStatus? Status = null, bool OnlyNeedingAttention = false);

public class HiveService(Database database) : EntityService<Hive>(database)
{
    public Task<List<HiveRow>> SearchAsync(HiveFilter filter) => Database.RunAsync(db =>
    {
        var query = WithRecords(db);
        if (filter.ApiaryId is not null)
            query = query.Where(h => h.ApiaryId == filter.ApiaryId);
        if (filter.Status is not null)
            query = query.Where(h => h.Status == filter.Status);

        // Text and warnings are checked in C#: SQLite cannot ignore case in letters like Š or Ë.
        return query.AsEnumerable()
            .Where(h => MatchesText(h, filter.Text.Trim()))
            .Select(h => HiveRow.From(h, HiveAdvisor.GetWarnings(h, Today), Today))
            .Where(row => !filter.OnlyNeedingAttention || row.Warnings != "")
            .ToList();
    });

    public Task<IReadOnlyList<string>> GetWarningsAsync(int hiveId) => Database.RunAsync(db =>
        WithRecords(db).FirstOrDefault(h => h.Id == hiveId) is { } hive ? HiveAdvisor.GetWarnings(hive, Today) : []);

    /// <summary>All hives ordered by code, together with their apiary and all records.</summary>
    internal static IQueryable<Hive> WithRecords(HiveLogContext db) => db.Hives
        .Include(h => h.Apiary)
        .Include(h => h.Inspections)
        .Include(h => h.Harvests)
        .Include(h => h.Treatments)
        .AsSplitQuery() // One query per table instead of one huge join.
        .OrderBy(h => h.Code);

    private static bool MatchesText(Hive hive, string text) =>
        text == "" || new[] { hive.Code, hive.Apiary?.Name ?? "", hive.Type.ToLabel(), hive.Notes }
            .Any(value => value.Contains(text, StringComparison.CurrentCultureIgnoreCase));

    protected override IEnumerable<ValidationError> CheckRules(HiveLogContext db, Hive hive)
    {
        if (!db.Apiaries.Any(a => a.Id == hive.ApiaryId))
            yield return new(nameof(Hive.ApiaryId), "Choose the apiary where the hive stands.");

        var otherCodes = db.Hives.Where(h => h.Id != hive.Id).Select(h => h.Code).ToList();
        if (otherCodes.Contains(hive.Code, StringComparer.CurrentCultureIgnoreCase))
            yield return new(nameof(Hive.Code), $"The code \"{hive.Code}\" is already used by another hive.");

        var stored = WithRecords(db).AsNoTracking().FirstOrDefault(h => h.Id == hive.Id);
        var firstRecord = stored?.AllRecords().MinBy(r => r.Date);
        if (firstRecord is not null && firstRecord.Date < hive.InstalledOn)
            yield return new(nameof(Hive.InstalledOn),
                $"This hive already has a record from {firstRecord.Date:dd.MM.yyyy}, so it cannot be installed later.");
    }
}
