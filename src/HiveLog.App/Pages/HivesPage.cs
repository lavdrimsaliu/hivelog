using HiveLog.App.Dialogs;
using HiveLog.App.Infrastructure;
using HiveLog.Core.Dtos;
using HiveLog.Core.Models;
using HiveLog.Core.Services;

namespace HiveLog.App.Pages;

/// <summary>Search, filter, sort, add, edit and delete hives, and open their journals.</summary>
public partial class HivesPage : PageBase
{
    private readonly AppServices services;
    private bool isFillingFilters;
    private int latestSearch;

    public HivesPage(AppServices services)
    {
        this.services = services;
        InitializeComponent();
        statusInput.ShowOptions([new("All", null), .. Option.FromEnum<HiveStatus>()]);
    }

    public override async Task RefreshAsync()
    {
        await FillApiaryFilterAsync();
        await SearchAsync();
    }

    private async Task FillApiaryFilterAsync()
    {
        var apiaries = await services.Apiaries.GetRowsAsync();
        isFillingFilters = true; // Filling the box is not a choice of the user, so do not search yet.
        apiaryInput.ShowOptions([new("All", null), .. apiaries.Select(a => new Option(a.Name, a.Id))]);
        isFillingFilters = false;
    }

    private async Task SearchAsync()
    {
        var thisSearch = ++latestSearch;
        var hives = await services.Hives.SearchAsync(new HiveFilter(
            searchInput.Text,
            apiaryInput.SelectedOption<int?>(),
            statusInput.SelectedOption<HiveStatus?>(),
            attentionInput.Checked));

        // While typing fast, an older search can finish last. Its result is out of date.
        if (thisSearch != latestSearch)
            return;
        hiveGrid.ShowRows(hives);
        journalButton.Enabled = editButton.Enabled = deleteButton.Enabled = hives.Count > 0;
        ShowStatus($"{hives.Count} {(hives.Count == 1 ? "hive" : "hives")} found. Click a column header to sort.");
    }

    // Wait until the user stops typing for a moment instead of searching after every letter.
    private void searchInput_TextChanged(object sender, EventArgs e)
    {
        searchTimer.Stop();
        searchTimer.Start();
    }

    private async void searchTimer_Tick(object? sender, EventArgs e)
    {
        searchTimer.Stop();
        await SearchAsync();
    }

    private async void filter_Changed(object sender, EventArgs e)
    {
        if (!isFillingFilters && IsHandleCreated)
            await SearchAsync();
    }

    private async void clearButton_Click(object sender, EventArgs e)
    {
        isFillingFilters = true;
        searchInput.Clear();
        apiaryInput.SelectedIndex = 0;
        statusInput.SelectedIndex = 0;
        attentionInput.Checked = false;
        isFillingFilters = false;
        searchTimer.Stop();
        await SearchAsync();
    }

    private async void journalButton_Click(object sender, EventArgs e) => await RunActionAsync(async () =>
    {
        if (await FindSelectedAsync() is not { } hive)
            return;
        using (var journal = new JournalForm(services, hive))
            journal.ShowDialog(this);
        await RefreshAsync();
    });

    private async void addButton_Click(object sender, EventArgs e) => await RunActionAsync(async () =>
    {
        var apiaries = await services.Apiaries.GetRowsAsync();
        if (apiaries.Count == 0)
        {
            MessageBox.Show("Please add an apiary first. A hive must stand somewhere.", "No apiary yet",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        var hive = new Hive
        {
            ApiaryId = apiaryInput.SelectedOption<int?>() ?? apiaries[0].Id,
            QueenYear = DateTime.Today.Year,
            InstalledOn = DateOnly.FromDateTime(DateTime.Today)
        };
        await EditAsync(new HiveForm(services.Hives, hive, apiaries), () => $"{hive.Code} added.");
    });

    private async void editButton_Click(object sender, EventArgs e) => await RunActionAsync(async () =>
    {
        if (await FindSelectedAsync() is { } hive)
            await EditAsync(new HiveForm(services.Hives, hive, await services.Apiaries.GetRowsAsync()), () => $"{hive.Code} saved.");
    });

    private async void deleteButton_Click(object sender, EventArgs e) => await RunActionAsync(async () =>
    {
        if (await FindSelectedAsync() is not { } hive)
            return;
        if (!Confirm($"Delete hive {hive.Code} with all its records? This cannot be undone.\n\n" +
                     "Tip: to keep the history of a hive that was sold or lost, change its status instead."))
            return;
        await services.Hives.DeleteAsync(hive.Id);
        await RefreshAsync();
        ShowStatus($"{hive.Code} deleted.");
    });

    private async Task<Hive?> FindSelectedAsync() =>
        hiveGrid.SelectedId is { } id ? await services.Hives.FindAsync(id) : null;
}
