namespace HiveLog.Core.Dtos;

/// <summary>One bar of a chart.</summary>
public record ChartPoint(string Label, double Value);

/// <summary>Everything the dashboard shows.</summary>
public record DashboardSummary(
    bool HasData,
    int ActiveHives,
    int Apiaries,
    double HoneyThisYear,
    double HoneyLastYear,
    int InspectionsLast30Days,
    IReadOnlyList<ChartPoint> HoneyByMonth,
    IReadOnlyList<HiveRow> HivesNeedingAttention);

/// <summary>Honey report of one year.</summary>
public record YearReport(
    int Year,
    double TotalKilograms,
    int HarvestCount,
    IReadOnlyList<ChartPoint> ByMonth,
    IReadOnlyList<ChartPoint> ByApiary,
    IReadOnlyList<ChartPoint> ByHoneyType,
    IReadOnlyList<HiveYieldRow> ByHive);
