namespace MyWeather.Api.Models;

/// <summary>
/// Projeção de temperatura e condições climáticas para 7 dias.
/// </summary>
public sealed record WeeklyForecastDto(
    double Latitude,
    double Longitude,
    string Timezone,
    IReadOnlyList<DailyForecastDto> Days);

/// <summary>
/// Dados climáticos resumidos de um único dia.
/// </summary>
public sealed record DailyForecastDto(
    DateOnly Date,
    double TempMinC,
    double TempMaxC,
    int PrecipitationProbabilityPercent,
    int WeatherCode,
    string WeatherDescription);
