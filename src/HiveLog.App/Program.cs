using HiveLog.App.Infrastructure;

namespace HiveLog.App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Safety net: an exception nobody handled becomes a message instead of a crash.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ErrorReporter.Show(e.Exception);

        Application.Run(new MainForm(new AppServices(AppPaths.DataFolder)));
    }
}
