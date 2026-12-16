namespace MyWeather.Web.Models;

/// <summary>
/// Modelo local do frontend para resultados de busca de cidades e pontos de interesse.
/// Desacoplado das entidades do backend.
/// </summary>
public sealed record CityViewModel(
    long Id,
    string Name,
    string Country,
    string? Region,
    double Latitude,
    double Longitude,
    string? PlaceType = null)
{
    public string DisplayName => string.IsNullOrWhiteSpace(Region)
        ? $"{Name}, {Country}"
        : $"{Name}, {Region} - {Country}";
}
