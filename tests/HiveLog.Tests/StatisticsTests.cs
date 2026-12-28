using System.Globalization;
using HiveLog.Core.Models;
using HiveLog.Core.Services;

namespace HiveLog.Tests;

public class StatisticsTests : TestDatabase
{
    private StatisticsService Statistics => new(Database);

    private Task ImportAsync(params Harvest[] harvests) => new BackupService(Database).ReplaceAllAsync(
    [
        new Apiary
        {
            Name = "Garden, \"old\"",
            Hives = [new Hive { Code = "=G1", QueenYear = 2024, InstalledOn = new(2024, 1, 1), Harvests = [.. harvests] }]
        }
    ]);

    [Fact]
    public async Task Year_report_adds_up_only_the_chosen_year()
    {
        await ImportAsync(
            new() { Date = new(2024, 5, 20), Kilograms = 10, HoneyType = HoneyType.Acacia },
            new() { Date = new(2025, 5, 20), Kilograms = 7.5, HoneyType = HoneyType.Acacia },
            new() { Date = new(2025, 7, 1), Kilograms = 2.5, HoneyType = HoneyType.Linden });

        var report = await Statistics.GetYearReportAsync(2025);

        Assert.Equal([2025, 2024], await Statistics.GetHarvestYearsAsync());
        Assert.Equal(10, report.TotalKilograms);
        Assert.Equal(12, report.ByMonth.Count);
        Assert.Equal(7.5, report.ByMonth[4].Value);
        Assert.Equal("Acacia", report.ByHoneyType[0].Label);
        Assert.Equal(100, Assert.Single(report.ByHive).Share);
    }

    [Fact]
    public async Task Year_without_harvest_gives_an_empty_report()
    {
        var report = await Statistics.GetYearReportAsync(1999);
        Assert.Equal(0, report.TotalKilograms);
        Assert.Empty(report.ByHive);
    }

    [Fact]
    public async Task Dashboard_of_an_empty_database_works()
    {
        var summary = await Statistics.GetDashboardAsync(Today);
        Assert.False(summary.HasData);
        Assert.Equal(0, summary.HoneyThisYear);
    }

    [Fact]
    public async Task Dashboard_matches_the_sample_data()
    {
        var sample = SampleData.Create(Today);
        await new BackupService(Database).ReplaceAllAsync(sample);
        var summary = await Statistics.GetDashboardAsync(Today);

        var hives = sample.SelectMany(a => a.Hives).ToList();
        Assert.Equal(hives.Count(h => h.Status == HiveStatus.Active), summary.ActiveHives);
        Assert.Equal(hives.SelectMany(h => h.Harvests).Where(h => h.Date.Year == Today.Year).Sum(h => h.Kilograms),
            summary.HoneyThisYear, precision: 6);
        Assert.Equal(summary.HoneyThisYear, summary.HoneyByMonth.Sum(p => p.Value), precision: 6);
    }

    [Fact]
    public async Task Csv_is_safe_for_Excel_and_uses_points_on_Macedonian_Windows()
    {
        await ImportAsync(new Harvest { Date = new(2025, 5, 20), Kilograms = 7.5 });
        var report = await Statistics.GetYearReportAsync(2025);

        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("mk-MK");
        try
        {
            var line = ReportWriter.ToCsv(report).Split("\r\n")[1];
            Assert.Equal("2025,\"'=G1\",\"Garden, \"\"old\"\"\",1,7.5", line);
            Assert.Contains("7.5 kg", ReportWriter.ToText(report));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }
}
