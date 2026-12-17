using System.Globalization;
using System.Net.Http.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using MyWeather.Api.Models;
using MyWeather.Api.Observability;
using MyWeather.Api.Services;

namespace MyWeather.Api.Infrastructure.OpenMeteo;

internal sealed class OpenMeteoClient(
    HttpClient httpClient,
    IMemoryCache cache,
    ILogger<OpenMeteoClient>? logger = null) : IWeatherProvider
{
    private static readonly TimeSpan ForecastCacheDuration = TimeSpan.FromMinutes(20);
    private static readonly TimeSpan CityCacheDuration = TimeSpan.FromHours(6);

    public async Task<IReadOnlyList<CityDto>> SearchCitiesAsync(
        string name,
        int limit,
        CancellationToken cancellationToken = default)
    {
        var lang = GetCurrentLanguage();
        var normalized = name.Trim().ToLowerInvariant();
        var cacheKey = $"cities:{lang}:{normalized}:{limit}";

        if (cache.TryGetValue(cacheKey, out IReadOnlyList<CityDto>? cached) && cached is not null)
        {
            WeatherTelemetry.CacheHits.Add(1, new KeyValuePair<string, object?>("operation", "cities"));
            logger?.LogInformation("City search cache hit for {Query} ({Language})", normalized, lang);
            return cached;
        }

        WeatherTelemetry.CacheMisses.Add(1, new KeyValuePair<string, object?>("operation", "cities"));
        logger?.LogInformation("City search cache miss for {Query} ({Language}), calling Open-Meteo", normalized, lang);

        var encodedName = Uri.EscapeDataString(name.Trim());
        var url = $"https://geocoding-api.open-meteo.com/v1/search?name={encodedName}&count={limit}&language={lang}&format=json";

        var response = await httpClient.GetFromJsonAsync<OpenMeteoGeocodingResponse>(url, cancellationToken);
        var results = response?.Results?
            .Select(r => new CityDto(
                r.Id,
                r.Name,
                r.Country ?? (lang == "en" ? "Unknown" : "Desconhecido"),
                r.Admin1,
                r.Latitude,
                r.Longitude,
                MapFeatureCode(r.FeatureCode, lang)))
            .ToArray() ?? [];

        cache.Set(cacheKey, (IReadOnlyList<CityDto>)results, CityCacheDuration);
        return results;
    }

    private static string GetCurrentLanguage() =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("en", StringComparison.OrdinalIgnoreCase)
            ? "en"
            : "pt";

    private static string MapFeatureCode(string? featureCode, string lang)
    {
        var isEn = lang == "en";
        return featureCode switch
        {
            "PPLC" => "Capital",
            "PPLA" or "PPLA2" or "PPLA3" or "PPLA4" or "PPL" => isEn ? "City" : "Cidade",
            "PPLX" => isEn ? "District / Neighborhood" : "Distrito / Bairro",
            "PRK" or "RES" or "RESN" or "PRKN" => isEn ? "Park / Reserve" : "Parque / Reserva",
            "MT" or "MTS" or "PK" => isEn ? "Mountain / Peak" : "Montanha / Pico",
            "ISL" or "ISLS" => isEn ? "Island" : "Ilha",
            "LK" or "LKS" => isEn ? "Lake" : "Lago",
            "ADM1" or "ADM2" or "ADM3" => isEn ? "Region / District" : "Região / Distrito",
            _ => isEn ? "Locality" : "Localidade"
        };
    }

    public async Task<WeeklyForecastDto?> GetWeeklyForecastAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default)
    {
        var lang = GetCurrentLanguage();
        var roundedLat = Math.Round(latitude, 2);
        var roundedLon = Math.Round(longitude, 2);
        var cacheKey = FormattableString.Invariant($"forecast:{lang}:{roundedLat:F2}:{roundedLon:F2}");

        if (cache.TryGetValue(cacheKey, out WeeklyForecastDto? cached) && cached is not null)
        {
            WeatherTelemetry.CacheHits.Add(1, new KeyValuePair<string, object?>("operation", "forecast"));
            logger?.LogInformation("Forecast cache hit for {Lat},{Lon} ({Language})", roundedLat, roundedLon, lang);
            return cached;
        }

        WeatherTelemetry.CacheMisses.Add(1, new KeyValuePair<string, object?>("operation", "forecast"));
        logger?.LogInformation("Forecast cache miss for {Lat},{Lon} ({Language}), calling Open-Meteo", roundedLat, roundedLon, lang);

        var latStr = latitude.ToString("F6", CultureInfo.InvariantCulture);
        var lonStr = longitude.ToString("F6", CultureInfo.InvariantCulture);
        var url =
            $"https://api.open-meteo.com/v1/forecast?latitude={latStr}&longitude={lonStr}" +
            "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max" +
            "&timezone=auto&forecast_days=7";

        var response = await httpClient.GetFromJsonAsync<OpenMeteoForecastResponse>(url, cancellationToken);
        if (response?.Daily is null)
        {
            return null;
        }

        var daily = response.Daily;
        var days = new List<DailyForecastDto>(daily.Time.Count);

        for (var i = 0; i < daily.Time.Count; i++)
        {
            var date = DateOnly.Parse(daily.Time[i], CultureInfo.InvariantCulture);
            var code = i < daily.WeatherCode.Count ? daily.WeatherCode[i] : 0;
            var tempMin = i < daily.TemperatureMin.Count ? daily.TemperatureMin[i] : 0;
            var tempMax = i < daily.TemperatureMax.Count ? daily.TemperatureMax[i] : 0;
            var precip = i < daily.PrecipitationProbabilityMax.Count ? daily.PrecipitationProbabilityMax[i] ?? 0 : 0;

            days.Add(new DailyForecastDto(
                date,
                tempMin,
                tempMax,
                precip,
                code,
                WeatherCodeMapper.GetDescription(code, lang)));
        }

        var forecast = new WeeklyForecastDto(
            response.Latitude,
            response.Longitude,
            response.Timezone ?? "UTC",
            days);

        cache.Set(cacheKey, forecast, ForecastCacheDuration);
        return forecast;
    }
}
