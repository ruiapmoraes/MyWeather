using System.Globalization;
using System.Net.Http.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using MyWeather.Api.Models;
using MyWeather.Api.Observability;
using MyWeather.Api.Services;

namespace MyWeather.Api.Infrastructure.Nominatim;

internal sealed class NominatimClient(
    HttpClient httpClient,
    IMemoryCache cache,
    ILogger<NominatimClient>? logger = null) : IReverseGeocodingProvider
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);

    public async Task<CityDto?> GetCityByCoordinatesAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default)
    {
        var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("en", StringComparison.OrdinalIgnoreCase)
            ? "en"
            : "pt";
        var acceptLang = lang == "en" ? "en-US" : "pt-BR";

        var roundedLat = Math.Round(latitude, 2);
        var roundedLon = Math.Round(longitude, 2);
        var cacheKey = FormattableString.Invariant($"reverse:{lang}:{roundedLat:F2}:{roundedLon:F2}");

        if (cache.TryGetValue(cacheKey, out CityDto? cached))
        {
            WeatherTelemetry.CacheHits.Add(1, new KeyValuePair<string, object?>("operation", "reverse_geocode"));
            logger?.LogInformation("Reverse geocode cache hit for {Lat},{Lon} ({Language})", roundedLat, roundedLon, lang);
            return cached;
        }

        WeatherTelemetry.CacheMisses.Add(1, new KeyValuePair<string, object?>("operation", "reverse_geocode"));
        logger?.LogInformation("Reverse geocode cache miss for {Lat},{Lon} ({Language}), calling Nominatim", roundedLat, roundedLon, lang);

        var latStr = latitude.ToString("F6", CultureInfo.InvariantCulture);
        var lonStr = longitude.ToString("F6", CultureInfo.InvariantCulture);
        var url = $"https://nominatim.openstreetmap.org/reverse?lat={latStr}&lon={lonStr}&format=jsonv2&zoom=14&accept-language={acceptLang}";

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.UserAgent.ParseAdd("MyWeatherPortfolio/1.0");

        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var payload = await response.Content.ReadFromJsonAsync<NominatimReverseResponse>(cancellationToken);
        var address = payload?.Address;
        if (payload is null || address is null)
        {
            return null;
        }

        var poi = address.NationalPark ?? address.Park ?? address.Leisure;
        var district = address.CityDistrict ?? address.Suburb ?? address.Neighbourhood;
        var cityBase = address.City ?? address.Town ?? address.Municipality ?? address.Village;

        var primaryName = poi ?? district ?? cityBase ?? payload.Name;
        if (string.IsNullOrWhiteSpace(primaryName))
        {
            return null;
        }

        var isEn = lang == "en";
        var placeType = poi is not null
            ? (isEn ? "Park / Point of Interest" : "Parque / Ponto de Interesse")
            : district is not null
                ? (isEn ? "District / Neighborhood" : "Distrito / Bairro")
                : (isEn ? "City" : "Cidade");

        var region = !string.IsNullOrWhiteSpace(cityBase) && !string.Equals(primaryName, cityBase, StringComparison.OrdinalIgnoreCase)
            ? $"{cityBase}, {address.State}".Trim(' ', ',')
            : address.State;

        var parsedLat = double.TryParse(payload.Lat, CultureInfo.InvariantCulture, out var latVal) ? latVal : latitude;
        var parsedLon = double.TryParse(payload.Lon, CultureInfo.InvariantCulture, out var lonVal) ? lonVal : longitude;

        var city = new CityDto(
            payload.PlaceId,
            primaryName,
            address.Country ?? (isEn ? "Unknown" : "Desconhecido"),
            region,
            parsedLat,
            parsedLon,
            placeType);

        cache.Set(cacheKey, city, CacheDuration);
        return city;
    }
}
