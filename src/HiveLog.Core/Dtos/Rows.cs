using System.ComponentModel;
using System.Globalization;
using HiveLog.Core.Models;
using HiveLog.Core.Services;

namespace HiveLog.Core.Dtos;

// Flat objects made for showing in a table. The attributes give the column headers;
// Browsable(false) hides a column that only the program needs.

/// <summary>A row that stands for one object in the database.</summary>
public interface ITableRow
{
    int Id { get; }
}

public class ApiaryRow : ITableRow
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

public class HiveRow : ITableRow
{
    [Browsable(false)] public int Id { get; init; }
    public string Code { get; init; } = "";
    public string Apiary { get; init; } = "";
    public string Type { get; init; } = "";
    public string Status { get; init; } = "";
    [DisplayName("Queen year")] public int QueenYear { get; init; }
    [DisplayName("Last inspection")] public DateOnly? LastInspection { get; init; }
    [DisplayName("This year (kg)")] public double HoneyThisYear { get; init; }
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

/// <summary>Base of the three journal tables. The date is declared below, so that it becomes the first column.</summary>
public abstract class RecordRow : ITableRow
{
    [Browsable(false)] public int Id { get; init; }
}

public class InspectionRow : RecordRow
{
    public DateOnly Date { get; init; }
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
    public DateOnly Date { get; init; }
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
    public DateOnly Date { get; init; }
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

public class WeatherRow
{
    public string Day { get; init; } = "";
    [DisplayName("Max °C")] public double MaxTemperature { get; init; }
    [DisplayName("Rain mm")] public double Rain { get; init; }
    [DisplayName("Wind km/h")] public double Wind { get; init; }
    [DisplayName("Open hives?")] public string Advice { get; init; } = "";

    public static WeatherRow From(WeatherDay day) => new()
    {
        Day = day.Date.ToString("ddd d MMM", CultureInfo.InvariantCulture),
        MaxTemperature = day.MaxTemperature, Rain = day.RainMillimetres, Wind = day.MaxWind, Advice = day.Advice
    };
}
