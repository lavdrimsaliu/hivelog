namespace HiveLog.App.Infrastructure;

/// <summary>
/// Runs what happens after a click. While one action is running a second click is ignored,
/// the wait cursor is shown, and an error ends in a message instead of a crash.
/// </summary>
public class ActionRunner(Control owner)
{
    private bool isRunning;

    public async Task RunAsync(Func<Task> action)
    {
        if (isRunning)
            return;

        isRunning = true;
        owner.UseWaitCursor = true;
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            ErrorReporter.Show(ex);
        }
        finally
        {
            owner.UseWaitCursor = false;
            isRunning = false;
        }
    }
}
