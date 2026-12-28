using System.Globalization;
using HiveLog.App.Infrastructure;
using HiveLog.Core.Rules;

namespace HiveLog.App.Dialogs;

/// <summary>
/// Base window for adding and editing. It owns the Save and Cancel buttons and shows validation
/// errors; the windows that inherit from it only add their fields and override <see cref="SaveAsync"/>.
/// </summary>
public partial class EditForm : Form
{
    private readonly Dictionary<string, Control> inputs = [];
    private readonly ActionRunner actions;

    public EditForm()
    {
        InitializeComponent();
        actions = new ActionRunner(this);
    }

    /// <summary>Copies the fields into the object and saves it.</summary>
    /// <exception cref="InvalidInputException">The input is wrong. The window stays open and shows why.</exception>
    protected virtual Task SaveAsync() => Task.CompletedTask;

    /// <summary>Connects a property name with its field, so an error can be shown next to it.</summary>
    protected void RegisterInput(string property, Control input) => inputs[property] = input;

    /// <summary>Reads a decimal number. Accepts 12.5 as well as 12,5.</summary>
    protected static double ReadNumber(string property, TextBox input, string errorMessage) =>
        double.TryParse(input.Text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
            ? number
            : throw new InvalidInputException([new(property, errorMessage)]);

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Theme.Apply(this);
    }

    private async void saveButton_Click(object? sender, EventArgs e) => await actions.RunAsync(async () =>
    {
        try
        {
            ShowErrors([]);
            await SaveAsync();
            DialogResult = DialogResult.OK; // Closes the window.
        }
        catch (InvalidInputException ex)
        {
            ShowErrors(ex.Errors);
        }
    });

    private void ShowErrors(IReadOnlyList<ValidationError> errors)
    {
        errorProvider.Clear();
        foreach (var error in errors)
        {
            if (inputs.TryGetValue(error.Field, out var input))
                errorProvider.SetError(input, error.Message);
        }

        var oldFooterHeight = footerLayout.Height;
        errorLabel.Text = string.Join(Environment.NewLine, errors.Select(e => e.Message));
        errorLabel.Visible = errors.Count > 0;
        footerLayout.PerformLayout();
        Height += footerLayout.Height - oldFooterHeight; // Make room, so the fields do not shrink.

        if (errors.Count > 0 && inputs.TryGetValue(errors[0].Field, out var firstWrongInput))
            firstWrongInput.Focus();
    }
}
