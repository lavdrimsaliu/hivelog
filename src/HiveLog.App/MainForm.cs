using HiveLog.App.Infrastructure;
using HiveLog.App.Pages;
using HiveLog.Core.Services;
using Microsoft.Data.Sqlite;

namespace HiveLog.App;

/// <summary>The main window: navigation on the left, the chosen page on the right.</summary>
public partial class MainForm : Form
{
    private readonly AppServices services;
    private readonly AppSettings settings;
    private readonly Dictionary<RadioButton, PageBase> pages;

    public MainForm(AppServices services)
    {
        this.services = services;
        settings = services.Settings.Load();
        InitializeComponent();
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        RestoreWindowSize();

        pages = new Dictionary<RadioButton, PageBase>
        {
            [dashboardButton] = new DashboardPage(services),
            [apiariesButton] = new ApiariesPage(services),
            [hivesButton] = new HivesPage(services),
            [reportsButton] = new ReportsPage(services),
            [dataButton] = new DataPage(services),
            [helpButton] = new HelpPage()
        };
        foreach (var page in pages.Values)
        {
            page.Dock = DockStyle.Fill;
            page.StatusChanged += (_, text) => statusLabel.Text = text;
        }
        UseTheme(settings.DarkTheme);
    }

    private async void MainForm_Load(object sender, EventArgs e)
    {
        if (!await OpenDatabaseAsync())
        {
            Close();
            return;
        }
        statusLabel.Text = "";
        navigationButtons.Enabled = true;
        dashboardButton.Checked = true; // Raises CheckedChanged, which opens the page.
    }

    /// <summary>Opens the database. When the file is damaged, offers to start with a new one.</summary>
    private async Task<bool> OpenDatabaseAsync()
    {
        try
        {
            await services.Database.InitializeAsync();
            return true;
        }
        catch (Exception ex) when (ex is SqliteException or IOException or UnauthorizedAccessException)
        {
            ErrorReporter.Log(ex);
            var answer = MessageBox.Show(
                $"The database could not be opened:\n{services.Database.FilePath}\n\n{ex.Message}\n\n" +
                "Start with a new, empty database? The old file is kept under another name.",
                "HiveLog", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
                return false;
        }

        try
        {
            services.Database.SetAsideDamagedFile();
            await services.Database.InitializeAsync();
            return true;
        }
        catch (Exception ex)
        {
            ErrorReporter.Show(ex);
            return false;
        }
    }

    private async void navigationButton_CheckedChanged(object sender, EventArgs e)
    {
        // The event also comes from the button that was switched off.
        if (sender is not RadioButton { Checked: true } button)
            return;

        var page = pages[button];
        titleLabel.Text = button.Text.Replace("&&", "&");
        statusLabel.Text = "";
        pagePanel.SuspendLayout();
        pagePanel.Controls.Clear();
        pagePanel.Controls.Add(page);
        pagePanel.ResumeLayout();
        try
        {
            await page.RefreshAsync();
        }
        catch (Exception ex)
        {
            ErrorReporter.Show(ex);
        }
    }

    private void themeButton_Click(object sender, EventArgs e) => UseTheme(!settings.DarkTheme);

    private void UseTheme(bool dark)
    {
        settings.DarkTheme = dark;
        themeButton.Text = dark ? "Light theme" : "Dark theme";
        Theme.Use(dark);
        Theme.Apply(this);
        foreach (var page in pages.Values)
            Theme.Apply(page); // Pages that are not visible right now are not part of the form.
    }

    private void RestoreWindowSize()
    {
        if (settings.WindowWidth > 0 && settings.WindowHeight > 0)
        {
            var screen = Screen.FromControl(this).WorkingArea;
            Size = new Size(Math.Min(settings.WindowWidth, screen.Width), Math.Min(settings.WindowHeight, screen.Height));
        }
        if (settings.WindowMaximized)
            WindowState = FormWindowState.Maximized;
    }

    private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        var size = WindowState == FormWindowState.Normal ? Size : RestoreBounds.Size;
        settings.WindowWidth = size.Width;
        settings.WindowHeight = size.Height;
        settings.WindowMaximized = WindowState == FormWindowState.Maximized;
        try
        {
            services.Settings.Save(settings);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ErrorReporter.Log(ex); // Losing the window size is no reason to stop the user from closing.
        }
    }
}
