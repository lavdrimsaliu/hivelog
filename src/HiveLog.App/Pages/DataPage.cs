using System.Diagnostics;
using HiveLog.App.Infrastructure;
using HiveLog.Core.Services;

namespace HiveLog.App.Pages;

/// <summary>Export and import of all data.</summary>
public partial class DataPage : PageBase
{
    private const string BackupFilter = "HiveLog backup (*.json)|*.json";

    private readonly AppServices services;

    public DataPage(AppServices services)
    {
        this.services = services;
        InitializeComponent();
    }

    private async void exportButton_Click(object sender, EventArgs e) => await RunActionAsync(async () =>
    {
        using var dialog = new SaveFileDialog { Filter = BackupFilter, FileName = $"HiveLog-{DateTime.Today:yyyy-MM-dd}.json" };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        await WithProgressAsync(() => services.Backup.ExportAsync(dialog.FileName));
        ShowStatus($"Backup saved to {dialog.FileName}");
    });

    private async void importButton_Click(object sender, EventArgs e) => await RunActionAsync(async () =>
    {
        using var dialog = new OpenFileDialog { Filter = BackupFilter };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        if (!Confirm($"Replace all current data with the content of \"{Path.GetFileName(dialog.FileName)}\"?"))
            return;

        var hiveCount = 0;
        await WithProgressAsync(async () =>
        {
            await SaveSafetyCopyAsync();
            hiveCount = await services.Backup.ImportAsync(dialog.FileName);
        });
        ShowStatus($"Import finished: {hiveCount} hives loaded.");
    });

    private async void sampleButton_Click(object sender, EventArgs e) => await RunActionAsync(async () =>
    {
        if (!Confirm("Replace all current data with the invented sample data?"))
            return;
        await WithProgressAsync(async () =>
        {
            await SaveSafetyCopyAsync();
            await services.Backup.ReplaceAllAsync(SampleData.Create(DateOnly.FromDateTime(DateTime.Today)));
        });
        ShowStatus("Sample data loaded.");
    });

    private async void folderButton_Click(object sender, EventArgs e) => await RunActionAsync(() =>
    {
        Process.Start(new ProcessStartInfo(AppPaths.DataFolder) { UseShellExecute = true });
        return Task.CompletedTask;
    });

    /// <summary>Exports the current data before it is replaced, so a mistake can be undone.</summary>
    private async Task SaveSafetyCopyAsync()
    {
        if ((await services.Apiaries.GetRowsAsync()).Count == 0)
            return;
        var path = Path.Combine(AppPaths.DataFolder, $"before-import-{DateTime.Now:yyyyMMdd-HHmmss}.json");
        await services.Backup.ExportAsync(path);
    }

    private async Task WithProgressAsync(Func<Task> work)
    {
        busyBar.Visible = true;
        try
        {
            await work();
        }
        finally
        {
            busyBar.Visible = false;
        }
    }
}
