using HiveLog.App.Infrastructure;
using HiveLog.Core.Dtos;
using HiveLog.Core.Models;
using HiveLog.Core.Services;

namespace HiveLog.App.Dialogs;

/// <summary>All inspections, harvests and treatments of one hive.</summary>
public partial class JournalForm : Form
{
    private readonly AppServices services;
    private readonly Hive hive;
    private readonly ActionRunner actions;
    private readonly Dictionary<RadioButton, JournalSection> sections;
    private JournalSection currentSection;

    public JournalForm(AppServices services, Hive hive)
    {
        this.services = services;
        this.hive = hive;
        actions = new ActionRunner(this);
        InitializeComponent();
        Text = $"Journal of hive {hive.Code}";
        titleLabel.Text = $"Hive {hive.Code}";

        sections = new Dictionary<RadioButton, JournalSection>
        {
            [inspectionsButton] = new JournalSection<Inspection, InspectionRow>(
                services.Inspections, InspectionRow.From, record => new InspectionForm(services.Inspections, record)),
            [harvestsButton] = new JournalSection<Harvest, HarvestRow>(
                services.Harvests, HarvestRow.From, record => new HarvestForm(services.Harvests, record)),
            [treatmentsButton] = new JournalSection<Treatment, TreatmentRow>(
                services.Treatments, TreatmentRow.From, record => new TreatmentForm(services.Treatments, record))
        };
        currentSection = sections[inspectionsButton];
    }

    private void JournalForm_Load(object sender, EventArgs e)
    {
        Theme.Apply(this);
        inspectionsButton.Checked = true; // Raises CheckedChanged, which loads the table.
    }

    private async void sectionButton_CheckedChanged(object sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } button)
            return;
        currentSection = sections[button];
        await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        var section = currentSection;
        await section.ShowRowsAsync(recordGrid, hive.Id);
        if (section != currentSection)
        {
            await RefreshAsync(); // The user switched while the rows were loading.
            return;
        }
        editButton.Enabled = deleteButton.Enabled = recordGrid.SelectedId is not null;

        var warnings = await services.Hives.GetWarningsAsync(hive.Id);
        warningLabel.Text = warnings.Count == 0 ? "No warnings for this hive." : string.Join("; ", warnings);
    }

    private async void addButton_Click(object sender, EventArgs e) => await actions.RunAsync(() =>
        EditAsync(currentSection.CreateAddForm(hive.Id)));

    private async void editButton_Click(object sender, EventArgs e) => await actions.RunAsync(async () =>
    {
        if (recordGrid.SelectedId is { } id && await currentSection.CreateEditFormAsync(id) is { } form)
            await EditAsync(form);
    });

    private async Task EditAsync(EditForm form)
    {
        using (form)
        {
            if (form.ShowDialog(this) != DialogResult.OK)
                return;
        }
        await RefreshAsync();
    }

    private async void deleteButton_Click(object sender, EventArgs e) => await actions.RunAsync(async () =>
    {
        if (recordGrid.SelectedId is not { } id)
            return;
        var answer = MessageBox.Show("Delete the selected record? This cannot be undone.", "Please confirm",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes)
            return;
        await currentSection.DeleteAsync(id);
        await RefreshAsync();
    });

    private void closeButton_Click(object sender, EventArgs e) => Close();
}
