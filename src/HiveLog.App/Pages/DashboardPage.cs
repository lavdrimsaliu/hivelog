using HiveLog.App.Dialogs;
using HiveLog.Core.Dtos;
using HiveLog.Core.Services;

namespace HiveLog.App.Pages;

/// <summary>Overview: key numbers, honey chart, weather advice and hives that need attention.</summary>
public partial class DashboardPage : PageBase
{
    private readonly AppServices services;
    private CancellationTokenSource weatherRequest = new();

    public DashboardPage(AppServices services)
    {
        this.services = services;
        InitializeComponent();
    }

    public override async Task RefreshAsync()
    {
        var summary = await services.Statistics.GetDashboardAsync(DateOnly.FromDateTime(DateTime.Today));

        hivesTile.ShowValue($"{summary.ActiveHives}", $"in {summary.Apiaries} {(summary.Apiaries == 1 ? "apiary" : "apiaries")}");
        honeyTile.ShowValue($"{summary.HoneyThisYear:0.0} kg", $"last year {summary.HoneyLastYear:0.0} kg");
        attentionTile.ShowValue($"{summary.HivesNeedingAttention.Count}", $"of {summary.ActiveHives} active hives");
        inspectionsTile.ShowValue($"{summary.InspectionsLast30Days}", "in the last 30 days");
        honeyChart.ShowPoints(summary.HoneyByMonth);

        sampleDataButton.Visible = !summary.HasData;
        weatherApiaryInput.Visible = summary.HasData;
        attentionGrid.EmptyText = summary.HasData
            ? "All hives are fine."
            : "Welcome! Add your first apiary on the Apiaries page, or look around with sample data.";
        attentionGrid.ShowRows(summary.HivesNeedingAttention);

        await ShowApiariesForWeatherAsync();
    }

    private async Task ShowApiariesForWeatherAsync()
    {
        var previousId = (weatherApiaryInput.SelectedItem as ApiaryRow)?.Id;
        var apiaries = await services.Apiaries.GetRowsAsync();
        weatherApiaryInput.DataSource = apiaries; // Selects the first apiary and raises SelectedIndexChanged.
        if (apiaries.FindIndex(a => a.Id == previousId) is var index and > 0)
            weatherApiaryInput.SelectedIndex = index;
    }

    private async void weatherApiaryInput_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Stop a request that is still running, so an old answer cannot replace the new one.
        weatherRequest.Cancel();
        weatherRequest = new CancellationTokenSource();
        var cancellation = weatherRequest.Token;

        if (weatherApiaryInput.SelectedItem is not ApiaryRow apiary)
        {
            ShowWeather([], "Add an apiary to see its forecast.");
            return;
        }
        try
        {
            ShowWeather([], "Loading the forecast...");
            var days = await services.Weather.GetForecastAsync(apiary.Latitude, apiary.Longitude, cancellation);
            if (!cancellation.IsCancellationRequested)
                ShowWeather(days.Select(WeatherRow.From).ToList(), "The service has no forecast for this place.");
        }
        catch (OperationCanceledException)
        {
            // The user chose another apiary. Its own request shows the result.
        }
        catch (WeatherUnavailableException)
        {
            if (!cancellation.IsCancellationRequested)
                ShowWeather([], "No forecast. Please check the internet connection.");
        }
    }

    private void ShowWeather(IReadOnlyList<WeatherRow> rows, string emptyText)
    {
        weatherGrid.EmptyText = emptyText;
        weatherGrid.ShowRows(rows);
    }

    private async void attentionGrid_RowActivated(object sender, EventArgs e) => await RunActionAsync(async () =>
    {
        if (attentionGrid.SelectedId is not { } id || await services.Hives.FindAsync(id) is not { } hive)
            return;
        using (var journal = new JournalForm(services, hive))
            journal.ShowDialog(this);
        await RefreshAsync();
    });

    private async void sampleDataButton_Click(object sender, EventArgs e) => await RunActionAsync(async () =>
    {
        await services.Backup.ReplaceAllAsync(SampleData.Create(DateOnly.FromDateTime(DateTime.Today)));
        await RefreshAsync();
        ShowStatus("Sample data loaded. You can remove it by deleting the apiaries.");
    });
}
