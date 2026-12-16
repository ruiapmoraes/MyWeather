using System.Text.Json.Serialization;

namespace MyWeather.Api.Infrastructure.OpenMeteo;

internal sealed record OpenMeteoGeocodingResponse(
    [property: JsonPropertyName("results")] IReadOnlyList<OpenMeteoGeocodingResult>? Results);

internal sealed record OpenMeteoGeocodingResult(
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("latitude")] double Latitude,
    [property: JsonPropertyName("longitude")] double Longitude,
    [property: JsonPropertyName("country")] string? Country,
    [property: JsonPropertyName("admin1")] string? Admin1,
    [property: JsonPropertyName("feature_code")] string? FeatureCode);

internal sealed record OpenMeteoForecastResponse(
    [property: JsonPropertyName("latitude")] double Latitude,
    [property: JsonPropertyName("longitude")] double Longitude,
    [property: JsonPropertyName("timezone")] string? Timezone,
    [property: JsonPropertyName("daily")] OpenMeteoDailyData? Daily);

internal sealed record OpenMeteoDailyData(
    [property: JsonPropertyName("time")] IReadOnlyList<string> Time,
    [property: JsonPropertyName("weather_code")] IReadOnlyList<int> WeatherCode,
    [property: JsonPropertyName("temperature_2m_max")] IReadOnlyList<double> TemperatureMax,
    [property: JsonPropertyName("temperature_2m_min")] IReadOnlyList<double> TemperatureMin,
    [property: JsonPropertyName("precipitation_probability_max")] IReadOnlyList<int?> PrecipitationProbabilityMax);
