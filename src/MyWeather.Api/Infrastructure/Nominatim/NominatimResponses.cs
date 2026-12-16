using System.Text.Json.Serialization;

namespace MyWeather.Api.Infrastructure.Nominatim;

internal sealed record NominatimReverseResponse(
    [property: JsonPropertyName("place_id")] long PlaceId,
    [property: JsonPropertyName("lat")] string? Lat,
    [property: JsonPropertyName("lon")] string? Lon,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("category")] string? Category,
    [property: JsonPropertyName("type")] string? Type,
    [property: JsonPropertyName("address")] NominatimAddress? Address);

internal sealed record NominatimAddress(
    [property: JsonPropertyName("national_park")] string? NationalPark,
    [property: JsonPropertyName("park")] string? Park,
    [property: JsonPropertyName("leisure")] string? Leisure,
    [property: JsonPropertyName("city_district")] string? CityDistrict,
    [property: JsonPropertyName("suburb")] string? Suburb,
    [property: JsonPropertyName("neighbourhood")] string? Neighbourhood,
    [property: JsonPropertyName("city")] string? City,
    [property: JsonPropertyName("town")] string? Town,
    [property: JsonPropertyName("village")] string? Village,
    [property: JsonPropertyName("municipality")] string? Municipality,
    [property: JsonPropertyName("state")] string? State,
    [property: JsonPropertyName("country")] string? Country);
