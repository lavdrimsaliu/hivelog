using HiveLog.Core.Models;
using HiveLog.Core.Services;

namespace HiveLog.App.Dialogs;

public partial class InspectionForm : EditForm
{
    private readonly RecordService<Inspection> inspections;
    private readonly Inspection inspection;

    public InspectionForm(RecordService<Inspection> inspections, Inspection inspection)
    {
        this.inspections = inspections;
        this.inspection = inspection;
        InitializeComponent();
        RegisterInput(nameof(Inspection.Date), dateInput);

        Text = inspection.Id == 0 ? "Add inspection" : "Edit inspection";
        dateInput.Value = inspection.Date.ToDateTime(TimeOnly.MinValue);
        framesInput.Value = inspection.FramesOfBees;
        queenSeenInput.Checked = inspection.QueenSeen;
        miteTestInput.Checked = inspection.MitesInSample is not null;
        mitesInput.Value = inspection.MitesInSample ?? 0;
        mitesInput.Enabled = miteTestInput.Checked;
        notesInput.Text = inspection.Notes;
    }

    protected override Task SaveAsync()
    {
        inspection.Date = DateOnly.FromDateTime(dateInput.Value);
        inspection.FramesOfBees = (int)framesInput.Value;
        inspection.QueenSeen = queenSeenInput.Checked;
        inspection.MitesInSample = miteTestInput.Checked ? (int)mitesInput.Value : null; // "No test" is not "0 mites".
        inspection.Notes = notesInput.Text.Trim();
        return inspections.SaveAsync(inspection);
    }

    private void miteTestInput_CheckedChanged(object sender, EventArgs e) => mitesInput.Enabled = miteTestInput.Checked;
}
