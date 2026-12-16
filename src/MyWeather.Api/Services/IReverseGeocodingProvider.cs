using MyWeather.Api.Models;

namespace MyWeather.Api.Services;

/// <summary>
/// Contrato para geocodificação reversa (coordenadas -> cidade).
/// </summary>
public interface IReverseGeocodingProvider
{
    Task<CityDto?> GetCityByCoordinatesAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default);
}
