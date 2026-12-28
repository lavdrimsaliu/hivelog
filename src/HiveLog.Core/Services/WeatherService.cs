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

/// <summary>A town found by its name.</summary>
public record Place(string Name, string? Country, double Latitude, double Longitude);

/// <summary>Thrown when the web service gives no usable answer, for example without internet.</summary>
public class WeatherUnavailableException(Exception inner)
    : Exception("The weather service cannot be reached right now.", inner);

/// <summary>Uses the free Open-Meteo web API (no account or key needed).</summary>
public class WeatherService(HttpClient http)
{
    private const int ForecastDays = 5;
    private static readonly TimeSpan KeepFor = TimeSpan.FromMinutes(30);

    /// <summary>Forecasts that were loaded a short time ago, so changing pages does not ask the server again.</summary>
    private readonly Dictionary<string, (DateTime LoadedAt, IReadOnlyList<WeatherDay> Days)> recentForecasts = [];

    public async Task<IReadOnlyList<WeatherDay>> GetForecastAsync(
        double latitude, double longitude, CancellationToken cancellation = default)
    {
        // Invariant: the web address needs 41.99, but Macedonian Windows would write 41,99.
        var url = string.Create(CultureInfo.InvariantCulture,
            $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}" +
            $"&daily=temperature_2m_max,precipitation_sum,wind_speed_10m_max" +
            $"&timezone=auto&forecast_days={ForecastDays}");
        if (recentForecasts.TryGetValue(url, out var recent) && DateTime.Now - recent.LoadedAt < KeepFor)
            return recent.Days;

        var response = await GetAsync<ForecastResponse>(url, cancellation);
        var days = ToDays(response.Daily);
        recentForecasts[url] = (DateTime.Now, days);
        return days;
    }

    /// <summary>Looks up the coordinates of a town. Returns null when the name is unknown.</summary>
    public async Task<Place?> FindPlaceAsync(string name, CancellationToken cancellation = default)
    {
        var url = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(name)}&count=1";
        var response = await GetAsync<PlacesResponse>(url, cancellation);
        return response.Results?.FirstOrDefault();
    }

    private async Task<T> GetAsync<T>(string url, CancellationToken cancellation)
    {
        try
        {
            return await http.GetFromJsonAsync<T>(url, cancellation) ?? throw new JsonException("Empty answer.");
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

    // The shape of the JSON answers. "required" makes a missing part a JsonException.
    private class PlacesResponse
    {
        public List<Place>? Results { get; init; } // Missing when nothing was found.
    }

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
