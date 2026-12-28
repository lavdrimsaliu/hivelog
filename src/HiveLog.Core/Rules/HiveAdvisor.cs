using HiveLog.Core.Models;

namespace HiveLog.Core.Rules;

/// <summary>Reads the records of a hive and says what the beekeeper should look at.</summary>
public static class HiveAdvisor
{
    public const int InspectionDaysInSeason = 14;
    public const int InspectionDaysOffSeason = 60;
    public const double MitePercentLimit = 3.0;
    public const int QueenAgeLimit = 3;
    public const int WeakColonyFrames = 4;

    /// <summary>From April to September colonies grow and must be checked often.</summary>
    public static bool IsSeason(DateOnly date) => date.Month is >= 4 and <= 9;

    /// <summary>Returns short warnings, or an empty list when the hive is fine or no longer active.</summary>
    public static IReadOnlyList<string> GetWarnings(Hive hive, DateOnly today)
    {
        var warnings = new List<string>();
        if (hive.Status != HiveStatus.Active)
            return warnings;

        var inspections = hive.Inspections.OrderByDescending(i => i.Date).ToList();
        var lastVisit = inspections.FirstOrDefault()?.Date ?? hive.InstalledOn;
        var daysSinceVisit = today.DayNumber - lastVisit.DayNumber;
        var allowedDays = IsSeason(today) ? InspectionDaysInSeason : InspectionDaysOffSeason;
        if (daysSinceVisit > allowedDays)
            warnings.Add($"Not inspected for {daysSinceVisit} days");

        var lastTest = inspections.FirstOrDefault(i => i.MitesInSample is not null);
        if (lastTest?.MitePercent >= MitePercentLimit && !hive.Treatments.Any(t => t.Date >= lastTest.Date))
            warnings.Add($"Mites at {lastTest.MitePercent:0.0}%, treat now");

        if (inspections.Count >= 2 && inspections.Take(2).All(i => !i.QueenSeen))
            warnings.Add("Queen not seen in the last 2 inspections");

        if (inspections.Count > 0 && IsSeason(today) && inspections[0].FramesOfBees < WeakColonyFrames)
            warnings.Add($"Weak colony, only {inspections[0].FramesOfBees} frames of bees");

        var queenAge = today.Year - hive.QueenYear;
        if (queenAge >= QueenAgeLimit)
            warnings.Add($"Queen is {queenAge} years old");

        return warnings;
    }
}
