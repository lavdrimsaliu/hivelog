using HiveLog.Core.Models;

namespace HiveLog.Core.Rules;

/// <summary>Rules that need more than one object. Used when saving one record and when importing a file.</summary>
public static class RecordRules
{
    /// <summary>A record cannot be older than its hive.</summary>
    public static ValidationError? CheckHiveExistedThen(HiveRecord record, Hive hive) =>
        record.Date < hive.InstalledOn
            ? new(nameof(HiveRecord.Date), $"Hive {hive.Code} was only installed on {hive.InstalledOn:dd.MM.yyyy}.")
            : null;

    /// <summary>Food safety: no honey may be harvested during the waiting time of a treatment.</summary>
    public static ValidationError? CheckWaitingTime(Harvest harvest, Treatment treatment)
    {
        var isDuringWaitingTime = harvest.Date >= treatment.Date && harvest.Date < treatment.SafeHarvestFrom;
        return isDuringWaitingTime
            ? new(nameof(HiveRecord.Date),
                $"The harvest of {harvest.Date:dd.MM.yyyy} falls in the waiting time of {treatment.Product} " +
                $"({treatment.Date:dd.MM.yyyy}). Honey is safe from {treatment.SafeHarvestFrom:dd.MM.yyyy}.")
            : null;
    }
}
