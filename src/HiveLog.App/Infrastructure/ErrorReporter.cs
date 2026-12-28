using HiveLog.Core.Rules;

namespace HiveLog.App.Infrastructure;

/// <summary>Turns exceptions into messages that a user understands.</summary>
public static class ErrorReporter
{
    public static void Show(Exception exception)
    {
        switch (exception)
        {
            case InvalidInputException:
                Show(exception.Message, "Please check", MessageBoxIcon.Warning);
                break;
            case IOException or UnauthorizedAccessException:
                Show($"The file could not be read or written.\n\n{exception.Message}", "File problem", MessageBoxIcon.Warning);
                break;
            default:
                Log(exception);
                Show("Something unexpected went wrong. Your saved data is not affected.\n\n" +
                     $"Details were written to:\n{AppPaths.ErrorLog}", "Unexpected error", MessageBoxIcon.Error);
                break;
        }
    }

    public static void Log(Exception exception)
    {
        try
        {
            Directory.CreateDirectory(AppPaths.DataFolder);
            File.AppendAllText(AppPaths.ErrorLog, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {exception}\n\n");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // If even the log cannot be written, the message box is all we can do.
        }
    }

    private static void Show(string text, string title, MessageBoxIcon icon) =>
        MessageBox.Show(text, title, MessageBoxButtons.OK, icon);
}
