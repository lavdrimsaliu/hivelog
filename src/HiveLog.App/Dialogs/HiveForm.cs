using HiveLog.App.Infrastructure;
using HiveLog.Core.Dtos;
using HiveLog.Core.Models;
using HiveLog.Core.Services;

namespace HiveLog.App.Dialogs;

public partial class HiveForm : EditForm
{
    private readonly HiveService hives;
    private readonly Hive hive;

    public HiveForm(HiveService hives, Hive hive, IEnumerable<ApiaryRow> apiaries)
    {
        this.hives = hives;
        this.hive = hive;
        InitializeComponent();
        RegisterInput(nameof(Hive.Code), codeInput);
        RegisterInput(nameof(Hive.ApiaryId), apiaryInput);
        RegisterInput(nameof(Hive.QueenYear), queenYearInput);
        RegisterInput(nameof(Hive.InstalledOn), installedOnInput);

        apiaryInput.ShowOptions(apiaries.Select(a => new Option(a.Name, a.Id)));
        typeInput.ShowOptions(Option.FromEnum<HiveType>());
        statusInput.ShowOptions(Option.FromEnum<HiveStatus>());

        Text = hive.Id == 0 ? "Add hive" : $"Edit hive {hive.Code}";
        codeInput.Text = hive.Code;
        apiaryInput.SelectValue(hive.ApiaryId);
        typeInput.SelectValue(hive.Type);
        statusInput.SelectValue(hive.Status);
        queenYearInput.Value = hive.QueenYear;
        installedOnInput.Value = hive.InstalledOn.ToDateTime(TimeOnly.MinValue);
        notesInput.Text = hive.Notes;
    }

    protected override Task SaveAsync()
    {
        hive.Code = codeInput.Text.Trim();
        hive.ApiaryId = apiaryInput.SelectedOption<int>();
        hive.Type = typeInput.SelectedOption<HiveType>();
        hive.Status = statusInput.SelectedOption<HiveStatus>();
        hive.QueenYear = (int)queenYearInput.Value;
        hive.InstalledOn = DateOnly.FromDateTime(installedOnInput.Value);
        hive.Notes = notesInput.Text.Trim();
        return hives.SaveAsync(hive);
    }
}
