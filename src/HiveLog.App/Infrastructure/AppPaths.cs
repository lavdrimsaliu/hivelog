namespace HiveLog.App.Infrastructure;

public static class AppPaths
{
    /// <summary>
    /// %LOCALAPPDATA%\HiveLog, where a normal user may always write. The environment
    /// variable HIVELOG_DATA can point to another folder, which is useful for testing.
    /// </summary>
    public static string DataFolder { get; } =
        Environment.GetEnvironmentVariable("HIVELOG_DATA")
        ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HiveLog");

    public static string ErrorLog => Path.Combine(DataFolder, "errors.log");
}
