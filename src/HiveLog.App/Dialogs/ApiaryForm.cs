using System.Globalization;
using HiveLog.App.Infrastructure;
using HiveLog.Core.Models;
using HiveLog.Core.Services;

namespace HiveLog.App.Dialogs;

public partial class ApiaryForm : EditForm
{
    private readonly AppServices services;
    private readonly Apiary apiary;

    public ApiaryForm(AppServices services, Apiary apiary)
    {
        this.services = services;
        this.apiary = apiary;
        InitializeComponent();
        RegisterInput(nameof(Apiary.Name), nameInput);
        RegisterInput(nameof(Apiary.Location), locationInput);
        RegisterInput(nameof(Apiary.Latitude), latitudeInput);
        RegisterInput(nameof(Apiary.Longitude), longitudeInput);

        Text = apiary.Id == 0 ? "Add apiary" : "Edit apiary";
        nameInput.Text = apiary.Name;
        locationInput.Text = apiary.Location;
        notesInput.Text = apiary.Notes;
        if (apiary.Id != 0) // A new apiary starts empty, because 0/0 would be a place in the Atlantic Ocean.
            ShowCoordinates(apiary.Latitude, apiary.Longitude);
    }

    protected override Task SaveAsync()
    {
        apiary.Name = nameInput.Text.Trim();
        apiary.Location = locationInput.Text.Trim();
        apiary.Latitude = ReadNumber(nameof(Apiary.Latitude), latitudeInput,
            "Latitude must be a number, for example 41.12. \"Find coordinates\" can fill it in for you.");
        apiary.Longitude = ReadNumber(nameof(Apiary.Longitude), longitudeInput,
            "Longitude must be a number, for example 20.80. \"Find coordinates\" can fill it in for you.");
        apiary.Notes = notesInput.Text.Trim();
        return services.Apiaries.SaveAsync(apiary);
    }

    private async void findButton_Click(object sender, EventArgs e)
    {
        var town = locationInput.Text.Trim();
        if (town == "")
        {
            findResultLabel.Text = "Enter the location first.";
            return;
        }

        findButton.Enabled = false;
        findResultLabel.Text = "Searching...";
        try
        {
            var place = await services.Weather.FindPlaceAsync(town);
            findResultLabel.Text = place is null ? "Not found. Try the nearest town." : $"{place.Name}, {place.Country}";
            if (place is not null)
                ShowCoordinates(place.Latitude, place.Longitude);
        }
        catch (WeatherUnavailableException)
        {
            findResultLabel.Text = "No connection.";
        }
        catch (Exception ex)
        {
            findResultLabel.Text = "";
            ErrorReporter.Show(ex);
        }
        finally
        {
            findButton.Enabled = true;
        }
    }

    private void ShowCoordinates(double latitude, double longitude)
    {
        latitudeInput.Text = latitude.ToString("0.####", CultureInfo.InvariantCulture);
        longitudeInput.Text = longitude.ToString("0.####", CultureInfo.InvariantCulture);
    }
}
