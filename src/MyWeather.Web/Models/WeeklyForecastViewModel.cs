namespace MyWeather.Web.Models;

/// <summary>
/// Modelo local do frontend para exibição da projeção semanal.
/// Desacoplado das entidades do backend.
/// </summary>
public sealed record WeeklyForecastViewModel(
    double Latitude,
    double Longitude,
    string Timezone,
    IReadOnlyList<DailyForecastViewModel> Days);

public sealed record DailyForecastViewModel(
    DateOnly Date,
    double TempMinC,
    double TempMaxC,
    int PrecipitationProbabilityPercent,
    int WeatherCode,
    string WeatherDescription);
