using HiveLog.App.Infrastructure;
using HiveLog.Core.Models;
using HiveLog.Core.Services;

namespace HiveLog.App.Dialogs;

public partial class TreatmentForm : EditForm
{
    /// <summary>Suggestions with a typical waiting time in days. The label of the real product decides.</summary>
    private static readonly Option[] KnownProducts =
        [new("Formic acid", 21), new("Oxalic acid", 0), new("Thymol", 30), new("Amitraz strips", 14)];

    private readonly TreatmentService treatments;
    private readonly Treatment treatment;

    public TreatmentForm(TreatmentService treatments, Treatment treatment)
    {
        this.treatments = treatments;
        this.treatment = treatment;
        InitializeComponent();
        RegisterInput(nameof(Treatment.Date), dateInput);
        RegisterInput(nameof(Treatment.Product), productInput);
        RegisterInput(nameof(Treatment.WithdrawalDays), withdrawalInput);

        productInput.Items.AddRange(KnownProducts);

        Text = treatment.Id == 0 ? "Add treatment" : "Edit treatment";
        dateInput.Value = treatment.Date.ToDateTime(TimeOnly.MinValue);
        productInput.Text = treatment.Product;
        withdrawalInput.Value = treatment.WithdrawalDays; // After the product, which suggests its own number.
        notesInput.Text = treatment.Notes;
    }

    protected override Task SaveAsync()
    {
        treatment.Date = DateOnly.FromDateTime(dateInput.Value);
        treatment.Product = productInput.Text.Trim();
        treatment.WithdrawalDays = (int)withdrawalInput.Value;
        treatment.Notes = notesInput.Text.Trim();
        return treatments.SaveAsync(treatment);
    }

    private void productInput_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (productInput.SelectedItem is Option { Value: int days })
            withdrawalInput.Value = days;
    }
}
