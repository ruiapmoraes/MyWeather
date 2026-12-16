using MyWeather.Api.Models;

namespace MyWeather.Api.Services;

/// <summary>
/// Contrato de provedor climático desacoplado da implementação externa.
/// </summary>
public interface IWeatherProvider
{
    Task<IReadOnlyList<CityDto>> SearchCitiesAsync(string name, int limit, CancellationToken cancellationToken = default);
    Task<WeeklyForecastDto?> GetWeeklyForecastAsync(double latitude, double longitude, CancellationToken cancellationToken = default);
}
