using System.Globalization;
using System.Text;
using HiveLog.Core.Dtos;

namespace HiveLog.Core.Services;

/// <summary>Turns reports and lists into text files.</summary>
public static class ReportWriter
{
    /// <summary>Readable report for printing or e-mail.</summary>
    public static string ToText(YearReport report)
    {
        var text = new StringBuilder();
        text.AppendLine($"HIVELOG HONEY REPORT {report.Year}");
        text.AppendLine(new string('=', 50));
        text.AppendLine(Invariant($"Total honey: {report.TotalKilograms:0.0} kg in {report.HarvestCount} harvests"));
        AppendSection(text, "By month", report.ByMonth.Where(p => p.Value > 0));
        AppendSection(text, "By apiary", report.ByApiary);
        AppendSection(text, "By honey type", report.ByHoneyType);
        AppendSection(text, "By hive", report.ByHive.Select(h => new ChartPoint($"{h.Hive} ({h.Apiary})", h.Kilograms)));
        return text.ToString();
    }

    /// <summary>Table for Excel: one line per hive.</summary>
    public static string ToCsv(YearReport report)
    {
        var csv = new StringBuilder("Year,Hive,Apiary,Harvests,Kilograms\r\n");
        foreach (var row in report.ByHive)
            csv.Append(Invariant(
                $"{report.Year},{Quote(row.Hive)},{Quote(row.Apiary)},{row.Harvests},{row.Kilograms:0.0}\r\n"));
        return csv.ToString();
    }

    private static void AppendSection(StringBuilder text, string title, IEnumerable<ChartPoint> points)
    {
        text.AppendLine().AppendLine(title).AppendLine(new string('-', 50));
        foreach (var point in points)
            text.AppendLine(Invariant($"{point.Label,-36}{point.Value,10:0.0} kg"));
    }

    /// <summary>
    /// Puts text in quotes, so commas and quotes inside a name do not break the table. A leading
    /// = + - or @ gets an apostrophe, because Excel would otherwise run the name as a formula.
    /// </summary>
    private static string Quote(string value)
    {
        if (value.Length > 0 && "=+-@".Contains(value[0]))
            value = "'" + value;
        return $"\"{value.Replace("\"", "\"\"")}\"";
    }

    /// <summary>Numbers always with a point, no matter which language Windows uses.</summary>
    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
