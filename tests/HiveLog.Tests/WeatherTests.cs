using System.Globalization;
using System.Net;
using HiveLog.Core.Services;

namespace HiveLog.Tests;

public class WeatherTests
{
    /// <summary>Plays the role of the internet: gives a fixed answer and remembers the address.</summary>
    private class FakeServer(HttpStatusCode status, string answer) : HttpMessageHandler
    {
        public string Address { get; private set; } = "";

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellation)
        {
            Address = request.RequestUri!.AbsoluteUri;
            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(answer, null, "application/json")
            });
        }
    }

    private const string TwoDays = """
        { "daily": {
            "time": ["2026-06-01", "2026-06-02", "2026-06-03"],
            "temperature_2m_max": [24.5, 12.0, null],
            "precipitation_sum": [0, 0, 0],
            "wind_speed_10m_max": [10, 10, 10] } }
        """;

    [Fact]
    public async Task Forecast_is_read_and_days_without_values_are_left_out()
    {
        var days = await new WeatherService(new HttpClient(new FakeServer(HttpStatusCode.OK, TwoDays))).GetForecastAsync(42, 21);
        Assert.Equal(["Yes, good day", "No, too cold"], days.Select(d => d.Advice));
    }

    [Fact]
    public async Task Coordinates_use_a_point_on_Macedonian_Windows()
    {
        var server = new FakeServer(HttpStatusCode.OK, TwoDays);
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("mk-MK");
        try
        {
            await new WeatherService(new HttpClient(server)).GetForecastAsync(41.965, 21.394);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
        Assert.Contains("latitude=41.965&longitude=21.394", server.Address);
    }

    [Theory]
    [InlineData("""{ "results": [ { "name": "Ohrid", "country": "North Macedonia", "latitude": 41.1, "longitude": 20.8 } ] }""", "Ohrid")]
    [InlineData("""{ "generationtime_ms": 0.1 }""", null)]
    public async Task Town_is_found_by_name_or_gives_null(string answer, string? expected)
    {
        var server = new FakeServer(HttpStatusCode.OK, answer);
        var place = await new WeatherService(new HttpClient(server)).FindPlaceAsync("Ohrid & more");
        Assert.Equal(expected, place?.Name);
        Assert.Contains("name=Ohrid%20%26%20more&count=1", server.Address);
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError, "")]
    [InlineData(HttpStatusCode.OK, "<html>login page</html>")]
    [InlineData(HttpStatusCode.OK, "{}")]
    public async Task Every_failure_becomes_one_friendly_exception(HttpStatusCode status, string answer)
    {
        var service = new WeatherService(new HttpClient(new FakeServer(status, answer)));
        await Assert.ThrowsAsync<WeatherUnavailableException>(() => service.GetForecastAsync(42, 21));
    }

    [Theory]
    [InlineData(20, 0, 10, "Yes, good day")]
    [InlineData(15, 0.9, 25, "Yes, good day")]
    [InlineData(20, 1, 10, "No, rain")]
    [InlineData(14.9, 0, 10, "No, too cold")]
    [InlineData(20, 0, 25.1, "No, too windy")]
    public void Advice_follows_the_limits(double temperature, double rain, double wind, string expected) =>
        Assert.Equal(expected, new WeatherDay(new(2026, 6, 1), temperature, rain, wind).Advice);
}
