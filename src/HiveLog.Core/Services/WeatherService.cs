using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HiveLog.Core.Services;

/// <summary>Forecast for one day with advice about opening hives.</summary>
public record WeatherDay(DateOnly Date, double MaxTemperature, double RainMillimetres, double MaxWind)
{
    public const double MinTemperature = 15;
    public const double MaxRain = 1;
    public const double WindLimit = 25;

    /// <summary>Bees should only be disturbed on warm, dry and calm days.</summary>
    public string Advice => this switch
    {
        { RainMillimetres: >= MaxRain } => "No, rain",
        { MaxTemperature: < MinTemperature } => "No, too cold",
        { MaxWind: > WindLimit } => "No, too windy",
        _ => "Yes, good day"
    };
}

/// <summary>Thrown when the forecast cannot be loaded, for example without internet.</summary>
public class WeatherUnavailableException(Exception inner)
    : Exception("The weather forecast is not available right now.", inner);

/// <summary>Reads the forecast from the free Open-Meteo web API (no account or key needed).</summary>
public class WeatherService(HttpClient http)
{
    private const int ForecastDays = 5;

    public async Task<IReadOnlyList<WeatherDay>> GetForecastAsync(
        double latitude, double longitude, CancellationToken cancellation = default)
    {
        // Invariant: the web address needs 41.99, but Macedonian Windows would write 41,99.
        var url = string.Create(CultureInfo.InvariantCulture,
            $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}" +
            $"&daily=temperature_2m_max,precipitation_sum,wind_speed_10m_max" +
            $"&timezone=auto&forecast_days={ForecastDays}");
        try
        {
            var response = await http.GetFromJsonAsync<ForecastResponse>(url, cancellation);
            return ToDays(response!.Daily);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException
            || (ex is TaskCanceledException && !cancellation.IsCancellationRequested)) // Timeout.
        {
            throw new WeatherUnavailableException(ex);
        }
    }

    private static List<WeatherDay> ToDays(DailyValues daily)
    {
        var days = new List<WeatherDay>();
        for (var i = 0; i < daily.Dates.Count; i++)
        {
            // The service sends null for values it does not know. Such a day is left out.
            if (daily.Temperatures.ElementAtOrDefault(i) is { } temperature
                && daily.Rain.ElementAtOrDefault(i) is { } rain
                && daily.Wind.ElementAtOrDefault(i) is { } wind)
                days.Add(new WeatherDay(daily.Dates[i], temperature, rain, wind));
        }
        return days;
    }

    // The shape of the JSON answer. "required" makes a missing part a JsonException.
    private class ForecastResponse
    {
        [JsonPropertyName("daily")] public required DailyValues Daily { get; init; }
    }

    private class DailyValues
    {
        [JsonPropertyName("time")] public required List<DateOnly> Dates { get; init; }
        [JsonPropertyName("temperature_2m_max")] public required List<double?> Temperatures { get; init; }
        [JsonPropertyName("precipitation_sum")] public required List<double?> Rain { get; init; }
        [JsonPropertyName("wind_speed_10m_max")] public required List<double?> Wind { get; init; }
    }
}
