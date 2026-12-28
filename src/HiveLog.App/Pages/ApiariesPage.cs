using HiveLog.App.Dialogs;
using HiveLog.Core.Models;

namespace HiveLog.App.Pages;

/// <summary>Add, view, edit and delete the places where hives stand.</summary>
public partial class ApiariesPage : PageBase
{
    private readonly AppServices services;

    public ApiariesPage(AppServices services)
    {
        this.services = services;
        InitializeComponent();
    }

    public override async Task RefreshAsync()
    {
        apiaryGrid.ShowRows(await services.Apiaries.GetRowsAsync());
        editButton.Enabled = deleteButton.Enabled = apiaryGrid.SelectedId is not null;
    }

    private async void addButton_Click(object sender, EventArgs e) => await RunActionAsync(async () =>
    {
        var apiary = new Apiary();
        await EditAsync(new ApiaryForm(services, apiary), () => $"{apiary.Name} added.");
    });

    private async void editButton_Click(object sender, EventArgs e) => await RunActionAsync(async () =>
    {
        if (await FindSelectedAsync() is { } apiary)
            await EditAsync(new ApiaryForm(services, apiary), () => $"{apiary.Name} saved.");
    });

    private async void deleteButton_Click(object sender, EventArgs e) => await RunActionAsync(async () =>
    {
        if (await FindSelectedAsync() is not { } apiary)
            return;
        if (!Confirm($"Delete the apiary \"{apiary.Name}\" with all its hives and their records? This cannot be undone."))
            return;
        await services.Apiaries.DeleteAsync(apiary.Id);
        await RefreshAsync();
        ShowStatus($"{apiary.Name} deleted.");
    });

    private async Task<Apiary?> FindSelectedAsync() =>
        apiaryGrid.SelectedId is { } id ? await services.Apiaries.FindAsync(id) : null;
}
