using System.Text.Json;

namespace HiveLog.Core.Services;

/// <summary>Small preferences of the user.</summary>
public class AppSettings
{
    public bool DarkTheme { get; set; }
    public int WindowWidth { get; set; }
    public int WindowHeight { get; set; }
    public bool WindowMaximized { get; set; }
}

/// <summary>Loads and saves the preferences as JSON.</summary>
public class SettingsService(string path)
{
    /// <summary>Missing or damaged settings are not worth an error message: use the defaults.</summary>
    public AppSettings Load()
    {
        try
        {
            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path)) ?? new AppSettings();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return new AppSettings();
        }
    }

    public void Save(AppSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        SafeFile.WriteAllText(path, JsonSerializer.Serialize(settings));
    }
}
