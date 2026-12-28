using HiveLog.Core.Rules;

namespace HiveLog.Core.Models;

/// <summary>Honey taken from a hive.</summary>
public class Harvest : HiveRecord
{
    public const double MaxKilograms = 150;

    public HoneyType HoneyType { get; set; }
    public double Kilograms { get; set; }

    public override IEnumerable<ValidationError> Validate(DateOnly today)
    {
        foreach (var error in base.Validate(today))
            yield return error;

        if (!Enum.IsDefined(HoneyType))
            yield return new(nameof(HoneyType), "Choose a honey type.");

        if (Kilograms is not (> 0 and <= MaxKilograms))
            yield return new(nameof(Kilograms), $"The weight must be more than 0 and at most {MaxKilograms} kg.");
    }
}
