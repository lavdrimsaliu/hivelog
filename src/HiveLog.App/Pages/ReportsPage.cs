using HiveLog.App.Infrastructure;
using HiveLog.Core.Dtos;
using HiveLog.Core.Services;

namespace HiveLog.App.Pages;

/// <summary>Honey statistics of one year with charts, a table and export to TXT or CSV.</summary>
public partial class ReportsPage : PageBase
{
    private const string ByApiary = "Apiary";
    private const string ByHoneyType = "Honey type";

    private readonly AppServices services;
    private YearReport? report;

    public ReportsPage(AppServices services)
    {
        this.services = services;
        InitializeComponent();
        groupInput.ShowOptions([new(ByApiary, ByApiary), new(ByHoneyType, ByHoneyType)]);
    }

    public override async Task RefreshAsync()
    {
        var years = await services.Statistics.GetHarvestYearsAsync();
        if (years.Count == 0)
            years.Add(DateTime.Today.Year);
        yearInput.ShowOptions(years.Select(year => new Option($"{year}", year)));
        await ShowReportAsync();
    }

    private async Task ShowReportAsync()
    {
        var year = yearInput.SelectedOption<int>();
        var newReport = await services.Statistics.GetYearReportAsync(year);
        if (year != yearInput.SelectedOption<int>())
            return; // Another year was chosen in the meantime.

        report = newReport;
        totalLabel.Text = $"Total {report.TotalKilograms:0.0} kg in {report.HarvestCount} harvests";
        monthChart.ShowPoints(report.ByMonth);
        hiveGrid.ShowRows(report.ByHive);
        saveTextButton.Enabled = saveCsvButton.Enabled = report.HarvestCount > 0;
        ShowGroupChart();
    }

    private void ShowGroupChart()
    {
        if (report is null)
            return;
        var byApiary = groupInput.SelectedOption<string>() == ByApiary;
        groupChart.Title = byApiary ? "Honey by apiary (kg)" : "Honey by honey type (kg)";
        groupChart.ShowPoints(byApiary ? report.ByApiary : report.ByHoneyType);
    }

    private async void yearInput_SelectedIndexChanged(object sender, EventArgs e) => await ShowReportAsync();

    private void groupInput_SelectedIndexChanged(object sender, EventArgs e) => ShowGroupChart();

    private async void saveTextButton_Click(object sender, EventArgs e) =>
        await SaveAsync("Text file (*.txt)|*.txt", "txt", ReportWriter.ToText);

    private async void saveCsvButton_Click(object sender, EventArgs e) =>
        await SaveAsync("CSV table for Excel (*.csv)|*.csv", "csv", ReportWriter.ToCsv);

    private Task SaveAsync(string filter, string extension, Func<YearReport, string> write) => RunActionAsync(async () =>
    {
        if (report is null)
            return;
        using var dialog = new SaveFileDialog { Filter = filter, FileName = $"HiveLog-{report.Year}.{extension}" };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        var content = write(report);
        await Task.Run(() => SafeFile.WriteAllText(dialog.FileName, content));
        ShowStatus($"Report saved to {dialog.FileName}");
    });
}
