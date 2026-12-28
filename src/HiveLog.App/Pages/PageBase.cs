using HiveLog.App.Dialogs;
using HiveLog.App.Infrastructure;

namespace HiveLog.App.Pages;

/// <summary>What all pages have in common.</summary>
public class PageBase : UserControl
{
    private readonly ActionRunner actions;

    public PageBase() => actions = new ActionRunner(this);

    /// <summary>Raised when the page wants to show a short message at the bottom of the window.</summary>
    public event EventHandler<string>? StatusChanged;

    /// <summary>Loads the data again. Called every time the page is opened.</summary>
    public virtual Task RefreshAsync() => Task.CompletedTask;

    protected void ShowStatus(string text) => StatusChanged?.Invoke(this, text);

    protected Task RunActionAsync(Func<Task> action) => actions.RunAsync(action);

    /// <summary>Opens an edit window. When the user saved, the page is refreshed.</summary>
    protected async Task EditAsync(EditForm form, Func<string> getMessage)
    {
        using (form)
        {
            if (form.ShowDialog(this) != DialogResult.OK)
                return;
        }
        await RefreshAsync();
        ShowStatus(getMessage()); // Asked only now, because the user may have changed the name.
    }

    /// <summary>Asks a yes/no question. "No" is preselected, because the answer "yes" deletes data.</summary>
    protected static bool Confirm(string question) =>
        MessageBox.Show(question, "Please confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;
}
