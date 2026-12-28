using System.Text.RegularExpressions;

namespace HiveLog.Core.Dtos;

public static partial class EnumLabels
{
    /// <summary>Turns an enum name into text for the user: LongHive becomes "Long Hive".</summary>
    public static string ToLabel(this Enum value) => WordStart().Replace(value.ToString(), " $1");

    [GeneratedRegex("(?<=[a-z])([A-Z])")]
    private static partial Regex WordStart();
}
