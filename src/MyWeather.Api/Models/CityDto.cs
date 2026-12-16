namespace MyWeather.Api.Models;

/// <summary>
/// Representa uma cidade, distrito ou ponto de interesse retornado pela API.
/// </summary>
public sealed record CityDto(
    long Id,
    string Name,
    string Country,
    string? Region,
    double Latitude,
    double Longitude,
    string? PlaceType = null);
