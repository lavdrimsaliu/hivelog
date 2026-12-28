using System.Globalization;
using HiveLog.Core.Data;
using HiveLog.Core.Dtos;
using HiveLog.Core.Models;
using HiveLog.Core.Rules;

namespace HiveLog.Core.Services;

/// <summary>Calculates the numbers for the dashboard and the yearly report.</summary>
public class StatisticsService(Database database)
{
    public Task<DashboardSummary> GetDashboardAsync(DateOnly today) => database.RunAsync(db =>
    {
        var hives = HiveService.WithRecords(db).ToList();
        var harvests = hives.SelectMany(h => h.Harvests).ToList();
        var needingAttention = hives
            .Select(h => HiveRow.From(h, HiveAdvisor.GetWarnings(h, today), today))
            .Where(row => row.Warnings != "")
            .ToList();

        return new DashboardSummary(
            HasData: db.Apiaries.Any(),
            ActiveHives: hives.Count(h => h.Status == HiveStatus.Active),
            Apiaries: db.Apiaries.Count(),
            HoneyThisYear: harvests.Where(h => h.Date.Year == today.Year).Sum(h => h.Kilograms),
            HoneyLastYear: harvests.Where(h => h.Date.Year == today.Year - 1).Sum(h => h.Kilograms),
            InspectionsLast30Days: hives.SelectMany(h => h.Inspections).Count(i => i.Date > today.AddDays(-30)),
            HoneyByMonth: SumByMonth(harvests.Where(h => h.Date.Year == today.Year)),
            HivesNeedingAttention: needingAttention);
    });

    /// <summary>Years that have at least one harvest, newest first.</summary>
    public Task<List<int>> GetHarvestYearsAsync() => database.RunAsync(db =>
        db.Harvests.Select(h => h.Date.Year).Distinct().OrderByDescending(year => year).ToList());

    public Task<YearReport> GetYearReportAsync(int year) => database.RunAsync(db =>
    {
        var harvests = HiveService.WithRecords(db).AsEnumerable()
            .SelectMany(h => h.Harvests)
            .Where(h => h.Date.Year == year)
            .ToList();
        var total = harvests.Sum(h => h.Kilograms);

        return new YearReport(
            year,
            total,
            harvests.Count,
            ByMonth: SumByMonth(harvests),
            ByApiary: SumBy(harvests, h => h.Hive!.Apiary!.Name),
            ByHoneyType: SumBy(harvests, h => h.HoneyType.ToLabel()),
            ByHive: harvests
                .GroupBy(h => h.Hive!)
                .Select(group => new HiveYieldRow
                {
                    Hive = group.Key.Code,
                    Apiary = group.Key.Apiary!.Name,
                    Harvests = group.Count(),
                    Kilograms = group.Sum(h => h.Kilograms),
                    Share = group.Sum(h => h.Kilograms) / total * 100
                })
                .OrderByDescending(row => row.Kilograms)
                .ToList());
    });

    /// <summary>Always returns 12 points, so months without honey stay visible as gaps.</summary>
    private static List<ChartPoint> SumByMonth(IEnumerable<Harvest> harvests)
    {
        var byMonth = harvests.ToLookup(h => h.Date.Month);
        return Enumerable.Range(1, 12)
            .Select(month => new ChartPoint(
                CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedMonthName(month),
                byMonth[month].Sum(h => h.Kilograms)))
            .ToList();
    }

    private static List<ChartPoint> SumBy(IEnumerable<Harvest> harvests, Func<Harvest, string> getLabel) => harvests
        .GroupBy(getLabel)
        .Select(group => new ChartPoint(group.Key, group.Sum(h => h.Kilograms)))
        .OrderByDescending(point => point.Value)
        .ToList();
}
