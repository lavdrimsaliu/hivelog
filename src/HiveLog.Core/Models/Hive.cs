using System.Text.Json.Serialization;
using HiveLog.Core.Rules;

namespace HiveLog.Core.Models;

/// <summary>One bee colony in its box. Belongs to one apiary and owns its records.</summary>
public class Hive : Entity
{
    public const int MaxCodeLength = 12;
    public const int OldestYear = 2000;

    public int ApiaryId { get; set; }

    [JsonIgnore] // The backup file nests hives inside apiaries; writing the parent again would be a loop.
    public Apiary? Apiary { get; set; }

    /// <summary>Short label painted on the box, for example "V-01". Unique.</summary>
    public string Code { get; set; } = "";
    public HiveType Type { get; set; }
    public HiveStatus Status { get; set; }
    public int QueenYear { get; set; }
    public DateOnly InstalledOn { get; set; }
    public string Notes { get; set; } = "";

    public List<Inspection> Inspections { get; set; } = [];
    public List<Harvest> Harvests { get; set; } = [];
    public List<Treatment> Treatments { get; set; } = [];

    /// <summary>All three kinds of records together, seen through their base class.</summary>
    public IEnumerable<HiveRecord> AllRecords() =>
        Inspections.Cast<HiveRecord>().Concat(Harvests).Concat(Treatments);

    public override IEnumerable<ValidationError> Validate(DateOnly today)
    {
        if (string.IsNullOrWhiteSpace(Code))
            yield return new(nameof(Code), "Enter a hive code, for example V-01.");
        else if (Code.Length > MaxCodeLength)
            yield return new(nameof(Code), $"The code can have at most {MaxCodeLength} characters.");

        if (!Enum.IsDefined(Type))
            yield return new(nameof(Type), "Choose a hive type.");

        if (!Enum.IsDefined(Status))
            yield return new(nameof(Status), "Choose a status.");

        if (QueenYear < OldestYear || QueenYear > today.Year)
            yield return new(nameof(QueenYear), $"The queen year must be between {OldestYear} and {today.Year}.");

        if (InstalledOn > today)
            yield return new(nameof(InstalledOn), "The installation date cannot be in the future.");
        else if (InstalledOn.Year < OldestYear)
            yield return new(nameof(InstalledOn), $"The installation date cannot be before {OldestYear}.");

        if (Notes.Length > MaxNotesLength)
            yield return new(nameof(Notes), $"Notes can have at most {MaxNotesLength} characters.");
    }
}
