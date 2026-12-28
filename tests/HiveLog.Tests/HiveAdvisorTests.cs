using HiveLog.Core.Models;
using HiveLog.Core.Rules;

namespace HiveLog.Tests;

public class HiveAdvisorTests
{
    private static readonly DateOnly InSeason = new(2026, 6, 15);
    private static readonly DateOnly InWinter = new(2026, 12, 15);

    private static Hive HealthyHive(DateOnly today) => new()
    {
        Code = "T-01", QueenYear = today.Year, InstalledOn = today.AddDays(-200),
        Inspections = [new() { Date = today.AddDays(-5), FramesOfBees = 10, QueenSeen = true }]
    };

    [Fact]
    public void Healthy_hive_has_no_warnings() =>
        Assert.Empty(HiveAdvisor.GetWarnings(HealthyHive(InSeason), InSeason));

    [Theory]
    [InlineData(14, false)] // Exactly at the limit is still fine.
    [InlineData(15, true)]
    public void Warns_when_inspection_is_overdue_in_season(int days, bool expected)
    {
        var hive = HealthyHive(InSeason);
        hive.Inspections[0].Date = InSeason.AddDays(-days);
        Assert.Equal(expected, HiveAdvisor.GetWarnings(hive, InSeason).Any(w => w.StartsWith("Not inspected")));
    }

    [Fact]
    public void Winter_allows_longer_time_between_inspections()
    {
        var hive = HealthyHive(InWinter);
        hive.Inspections[0].Date = InWinter.AddDays(-30);
        Assert.Empty(HiveAdvisor.GetWarnings(hive, InWinter));
    }

    [Theory]
    [InlineData(8, false)] // 2.7 %
    [InlineData(9, true)]  // 3.0 %
    public void Warns_from_three_percent_mites(int mites, bool expected)
    {
        var hive = HealthyHive(InSeason);
        hive.Inspections[0].MitesInSample = mites;
        Assert.Equal(expected, HiveAdvisor.GetWarnings(hive, InSeason).Any(w => w.StartsWith("Mites")));
    }

    [Fact]
    public void Treatment_after_the_mite_test_clears_the_warning()
    {
        var hive = HealthyHive(InSeason);
        hive.Inspections[0].MitesInSample = 20;
        hive.Treatments.Add(new() { Date = InSeason.AddDays(-1), Product = "Oxalic acid" });
        Assert.Empty(HiveAdvisor.GetWarnings(hive, InSeason));
    }

    [Fact]
    public void Several_problems_are_all_reported()
    {
        var hive = HealthyHive(InSeason);
        hive.QueenYear = 2023;
        hive.Inspections[0].FramesOfBees = 3;
        hive.Inspections[0].QueenSeen = false;
        hive.Inspections.Add(new() { Date = InSeason.AddDays(-12), FramesOfBees = 5, QueenSeen = false });
        Assert.Equal(3, HiveAdvisor.GetWarnings(hive, InSeason).Count);
    }

    [Fact]
    public void Lost_hive_is_never_reported()
    {
        var hive = HealthyHive(InSeason);
        hive.Status = HiveStatus.Lost;
        hive.QueenYear = 2010;
        Assert.Empty(HiveAdvisor.GetWarnings(hive, InSeason));
    }
}
