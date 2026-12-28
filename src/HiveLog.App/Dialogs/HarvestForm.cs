using System.Globalization;
using HiveLog.App.Infrastructure;
using HiveLog.Core.Models;
using HiveLog.Core.Services;

namespace HiveLog.App.Dialogs;

public partial class HarvestForm : EditForm
{
    private readonly HarvestService harvests;
    private readonly Harvest harvest;

    public HarvestForm(HarvestService harvests, Harvest harvest)
    {
        this.harvests = harvests;
        this.harvest = harvest;
        InitializeComponent();
        RegisterInput(nameof(Harvest.Date), dateInput);
        RegisterInput(nameof(Harvest.Kilograms), kilogramsInput);

        honeyTypeInput.ShowOptions(Option.FromEnum<HoneyType>());

        Text = harvest.Id == 0 ? "Add harvest" : "Edit harvest";
        dateInput.Value = harvest.Date.ToDateTime(TimeOnly.MinValue);
        honeyTypeInput.SelectValue(harvest.HoneyType);
        kilogramsInput.Text = harvest.Id == 0 ? "" : harvest.Kilograms.ToString(CultureInfo.InvariantCulture);
        notesInput.Text = harvest.Notes;
    }

    protected override Task SaveAsync()
    {
        harvest.Date = DateOnly.FromDateTime(dateInput.Value);
        harvest.HoneyType = honeyTypeInput.SelectedOption<HoneyType>();
        harvest.Kilograms = ReadNumber(nameof(Harvest.Kilograms), kilogramsInput, "The weight must be a number, for example 12.5.");
        harvest.Notes = notesInput.Text.Trim();
        return harvests.SaveAsync(harvest);
    }
}
