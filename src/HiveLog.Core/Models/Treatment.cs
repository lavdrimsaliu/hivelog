using HiveLog.Core.Rules;

namespace HiveLog.Core.Models;

/// <summary>A medicine given against mites. No honey may be taken until its waiting time is over.</summary>
public class Treatment : HiveRecord
{
    public const int MaxProductLength = 60;
    public const int MaxWithdrawalDays = 365;

    public string Product { get; set; } = "";

    /// <summary>Waiting time printed on the product, in days.</summary>
    public int WithdrawalDays { get; set; }

    /// <summary>First day on which honey may be harvested again.</summary>
    public DateOnly SafeHarvestFrom => Date.AddDays(WithdrawalDays);

    public override IEnumerable<ValidationError> Validate(DateOnly today)
    {
        foreach (var error in base.Validate(today))
            yield return error;

        if (string.IsNullOrWhiteSpace(Product))
            yield return new(nameof(Product), "Enter the product that was used.");
        else if (Product.Length > MaxProductLength)
            yield return new(nameof(Product), $"The product can have at most {MaxProductLength} characters.");

        if (WithdrawalDays is < 0 or > MaxWithdrawalDays)
            yield return new(nameof(WithdrawalDays), $"The waiting time must be between 0 and {MaxWithdrawalDays} days.");
    }
}
