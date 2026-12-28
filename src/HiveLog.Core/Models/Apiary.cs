using HiveLog.Core.Rules;

namespace HiveLog.Core.Models;

/// <summary>A place where hives stand.</summary>
public class Apiary : Entity
{
    public const int MaxNameLength = 60;

    public string Name { get; set; } = "";
    public string Location { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Notes { get; set; } = "";

    public List<Hive> Hives { get; set; } = [];

    public override IEnumerable<ValidationError> Validate(DateOnly today)
    {
        if (string.IsNullOrWhiteSpace(Name))
            yield return new(nameof(Name), "Enter a name for the apiary.");
        else if (Name.Length > MaxNameLength)
            yield return new(nameof(Name), $"The name can have at most {MaxNameLength} characters.");

        if (Location.Length > MaxNameLength)
            yield return new(nameof(Location), $"The location can have at most {MaxNameLength} characters.");

        // "is not (>= x and <= y)" also rejects NaN, which "< x or > y" would let through.
        if (Latitude is not (>= -90 and <= 90))
            yield return new(nameof(Latitude), "Latitude must be between -90 and 90.");

        if (Longitude is not (>= -180 and <= 180))
            yield return new(nameof(Longitude), "Longitude must be between -180 and 180.");

        if (Notes.Length > MaxNotesLength)
            yield return new(nameof(Notes), $"Notes can have at most {MaxNotesLength} characters.");
    }
}
