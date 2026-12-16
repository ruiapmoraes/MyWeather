using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.Extensions.Caching.Memory;
using MyWeather.Api.Infrastructure.OpenMeteo;

namespace MyWeather.Api.Tests;

public class OpenMeteoClientTests
{
    [Fact]
    public async Task SearchCitiesAsync_ReturnsMappedCities_AndCachesResult()
    {
        const string json = """
        {
          "results": [
            {
              "id": 3448439,
              "name": "São Paulo",
              "latitude": -23.5475,
              "longitude": -46.63611,
              "country": "Brazil",
              "admin1": "São Paulo"
            }
          ]
        }
        """;

        var handler = new StubHttpMessageHandler(json);
        using var httpClient = new HttpClient(handler);
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = new OpenMeteoClient(httpClient, cache);

        var firstCall = await client.SearchCitiesAsync("São Paulo", 5);
        var secondCall = await client.SearchCitiesAsync("São Paulo", 5);

        Assert.Single(firstCall);
        Assert.Equal("São Paulo", firstCall[0].Name);
        Assert.Equal("Brazil", firstCall[0].Country);
        Assert.Equal(-23.5475, firstCall[0].Latitude);
        Assert.Single(secondCall);
        Assert.Equal(1, handler.CallCount);
    }

    [Fact]
    public async Task GetWeeklyForecastAsync_ReturnsSevenDays_WithDescriptions()
    {
        const string json = """
        {
          "latitude": -23.55,
          "longitude": -46.63,
          "timezone": "America/Sao_Paulo",
          "daily": {
            "time": ["2026-12-16", "2026-12-17", "2026-12-18", "2026-12-19", "2026-12-20", "2026-12-21", "2026-12-22"],
            "weather_code": [0, 2, 61, 3, 95, 1, 0],
            "temperature_2m_max": [28.5, 27.0, 24.2, 25.1, 26.8, 29.0, 30.1],
            "temperature_2m_min": [18.1, 17.8, 16.5, 17.0, 18.4, 19.2, 19.5],
            "precipitation_probability_max": [10, 20, 80, 40, 90, 15, 5]
          }
        }
        """;

        var handler = new StubHttpMessageHandler(json);
        using var httpClient = new HttpClient(handler);
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = new OpenMeteoClient(httpClient, cache);

        var previousCulture = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = new CultureInfo("pt-BR");
            var forecast = await client.GetWeeklyForecastAsync(-23.55, -46.63);

            Assert.NotNull(forecast);
            Assert.Equal("America/Sao_Paulo", forecast.Timezone);
            Assert.Equal(7, forecast.Days.Count);
            Assert.Equal("Céu limpo", forecast.Days[0].WeatherDescription);
            Assert.Equal("Chuva", forecast.Days[2].WeatherDescription);
            Assert.Equal(28.5, forecast.Days[0].TempMaxC);
            Assert.Equal(18.1, forecast.Days[0].TempMinC);

            CultureInfo.CurrentUICulture = new CultureInfo("en-US");
            var forecastEn = await client.GetWeeklyForecastAsync(-23.55, -46.63);
            Assert.NotNull(forecastEn);
            Assert.Equal("Clear sky", forecastEn.Days[0].WeatherDescription);
            Assert.Equal("Rain", forecastEn.Days[2].WeatherDescription);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previousCulture;
        }
    }

    private sealed class StubHttpMessageHandler(string responseJson) : HttpMessageHandler
    {
        public int CallCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            CallCount++;
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            };
            return Task.FromResult(response);
        }
    }
}
