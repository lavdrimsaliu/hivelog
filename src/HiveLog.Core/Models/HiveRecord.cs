using System.Text.Json.Serialization;
using HiveLog.Core.Rules;

namespace HiveLog.Core.Models;

/// <summary>
/// Something that happened to a hive on one day. Inspection, Harvest and Treatment
/// inherit the shared fields and checks from here and add their own.
/// </summary>
public abstract class HiveRecord : Entity
{
    public int HiveId { get; set; }

    [JsonIgnore]
    public Hive? Hive { get; set; }

    public DateOnly Date { get; set; }
    public string Notes { get; set; } = "";

    public override IEnumerable<ValidationError> Validate(DateOnly today)
    {
        if (Date > today)
            yield return new(nameof(Date), "The date cannot be in the future.");

        if (Notes.Length > MaxNotesLength)
            yield return new(nameof(Notes), $"Notes can have at most {MaxNotesLength} characters.");
    }
}
