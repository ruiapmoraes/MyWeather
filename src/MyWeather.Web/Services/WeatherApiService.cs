using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using MyWeather.Web.Models;

namespace MyWeather.Web.Services;

public sealed class WeatherApiService(HttpClient httpClient)
{
    public async Task<IReadOnlyList<CityViewModel>> SearchCitiesAsync(
        string name,
        int limit = 5,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 2)
        {
            return [];
        }

        var encoded = Uri.EscapeDataString(name.Trim());
        using var request = CreateRequest($"/api/cities?name={encoded}&limit={limit}");
        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<IReadOnlyList<CityViewModel>>(cancellationToken);
        return result ?? [];
    }

    public async Task<WeeklyForecastViewModel?> GetWeeklyForecastAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default)
    {
        var lat = latitude.ToString("F4", CultureInfo.InvariantCulture);
        var lon = longitude.ToString("F4", CultureInfo.InvariantCulture);

        using var request = CreateRequest($"/api/weather/forecast?lat={lat}&lon={lon}");
        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<WeeklyForecastViewModel>(cancellationToken);
    }

    public async Task<CityViewModel?> ReverseGeocodeAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default)
    {
        var lat = latitude.ToString("F4", CultureInfo.InvariantCulture);
        var lon = longitude.ToString("F4", CultureInfo.InvariantCulture);

        using var request = CreateRequest($"/api/cities/reverse?lat={lat}&lon={lon}");
        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<CityViewModel>(cancellationToken);
    }

    private static HttpRequestMessage CreateRequest(string relativeUrl)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, relativeUrl);
        var cultureName = CultureInfo.CurrentUICulture.Name;
        if (!string.IsNullOrWhiteSpace(cultureName))
        {
            request.Headers.AcceptLanguage.Add(new StringWithQualityHeaderValue(cultureName));
        }

        return request;
    }
}
