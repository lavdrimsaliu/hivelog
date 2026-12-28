using System.ComponentModel;
using HiveLog.Core.Models;

namespace HiveLog.Core.Dtos;

// Flat objects made for showing in a table. The attributes give the column headers;
// Browsable(false) hides a column that only the program needs.

public class ApiaryRow
{
    [Browsable(false)] public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Location { get; init; } = "";
    [DisplayName("Active hives")] public int ActiveHives { get; init; }
    [DisplayName("All hives")] public int AllHives { get; init; }
    [DisplayName("Honey total (kg)")] public double HoneyTotal { get; init; }
    public string Notes { get; init; } = "";
    [Browsable(false)] public double Latitude { get; init; }
    [Browsable(false)] public double Longitude { get; init; }
}

public class HiveRow
{
    [Browsable(false)] public int Id { get; init; }
    public string Code { get; init; } = "";
    public string Apiary { get; init; } = "";
    public string Type { get; init; } = "";
    public string Status { get; init; } = "";
    [DisplayName("Queen year")] public int QueenYear { get; init; }
    [DisplayName("Last inspection")] public DateOnly? LastInspection { get; init; }
    [DisplayName("Honey this year (kg)")] public double HoneyThisYear { get; init; }
    [DisplayName("Needs attention")] public string Warnings { get; init; } = "";

    /// <summary>Builds the row from a hive that was loaded with its apiary and records.</summary>
    public static HiveRow From(Hive hive, IEnumerable<string> warnings, DateOnly today) => new()
    {
        Id = hive.Id,
        Code = hive.Code,
        Apiary = hive.Apiary?.Name ?? "",
        Type = hive.Type.ToLabel(),
        Status = hive.Status.ToLabel(),
        QueenYear = hive.QueenYear,
        LastInspection = hive.Inspections.Count == 0 ? null : hive.Inspections.Max(i => i.Date),
        HoneyThisYear = hive.Harvests.Where(h => h.Date.Year == today.Year).Sum(h => h.Kilograms),
        Warnings = string.Join("; ", warnings)
    };
}

/// <summary>The part that is the same in all three journal tables.</summary>
public abstract class RecordRow
{
    [Browsable(false)] public int Id { get; init; }
    public DateOnly Date { get; init; }
}

public class InspectionRow : RecordRow
{
    [DisplayName("Frames of bees")] public int FramesOfBees { get; init; }
    [DisplayName("Queen seen")] public string QueenSeen { get; init; } = "";
    [DisplayName("Mites (%)")] public double? MitePercent { get; init; }
    public string Notes { get; init; } = "";

    public static InspectionRow From(Inspection i) => new()
    {
        Id = i.Id, Date = i.Date, FramesOfBees = i.FramesOfBees,
        QueenSeen = i.QueenSeen ? "Yes" : "No", MitePercent = i.MitePercent, Notes = i.Notes
    };
}

public class HarvestRow : RecordRow
{
    [DisplayName("Honey type")] public string HoneyType { get; init; } = "";
    [DisplayName("Weight (kg)")] public double Kilograms { get; init; }
    public string Notes { get; init; } = "";

    public static HarvestRow From(Harvest h) => new()
    {
        Id = h.Id, Date = h.Date, HoneyType = h.HoneyType.ToLabel(), Kilograms = h.Kilograms, Notes = h.Notes
    };
}

public class TreatmentRow : RecordRow
{
    public string Product { get; init; } = "";
    [DisplayName("Waiting time (days)")] public int WithdrawalDays { get; init; }
    [DisplayName("Honey safe from")] public DateOnly SafeHarvestFrom { get; init; }
    public string Notes { get; init; } = "";

    public static TreatmentRow From(Treatment t) => new()
    {
        Id = t.Id, Date = t.Date, Product = t.Product,
        WithdrawalDays = t.WithdrawalDays, SafeHarvestFrom = t.SafeHarvestFrom, Notes = t.Notes
    };
}

public class HiveYieldRow
{
    public string Hive { get; init; } = "";
    public string Apiary { get; init; } = "";
    public int Harvests { get; init; }
    [DisplayName("Honey (kg)")] public double Kilograms { get; init; }
    [DisplayName("Share (%)")] public double Share { get; init; }
}
