using Microsoft.AspNetCore.Http.HttpResults;
using MyWeather.Api.Models;
using MyWeather.Api.Services;

namespace MyWeather.Api.Endpoints;

public static class CityEndpoints
{
    public static IEndpointRouteBuilder MapCityEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/cities")
            .WithTags("Cities")
            .RequireRateLimiting("api");

        group.MapGet("/", SearchCitiesAsync)
            .WithName("SearchCities")
            .WithSummary("Busca cidades por nome para centralizar o mapa.");

        group.MapGet("/reverse", ReverseGeocodeAsync)
            .WithName("ReverseGeocodeCity")
            .WithSummary("Identifica a cidade mais próxima de uma coordenada (latitude/longitude).");

        return app;
    }

    private static async Task<Results<Ok<CityDto>, ValidationProblem, NotFound>> ReverseGeocodeAsync(
        double lat,
        double lon,
        IReverseGeocodingProvider reverseGeocodingProvider,
        CancellationToken cancellationToken = default)
    {
        var errors = new Dictionary<string, string[]>();

        if (double.IsNaN(lat) || lat is < -90 or > 90)
        {
            errors[nameof(lat)] = ["Latitude deve estar entre -90 e 90."];
        }

        if (double.IsNaN(lon) || lon is < -180 or > 180)
        {
            errors[nameof(lon)] = ["Longitude deve estar entre -180 e 180."];
        }

        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        var city = await reverseGeocodingProvider.GetCityByCoordinatesAsync(lat, lon, cancellationToken);
        return city is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(city);
    }

    private static async Task<Results<Ok<IReadOnlyList<CityDto>>, ValidationProblem>> SearchCitiesAsync(
        string? name,
        IWeatherProvider weatherProvider,
        int limit = 5,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 2)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(name)] = ["Informe pelo menos 2 caracteres para buscar uma cidade."]
            });
        }

        var clampedLimit = Math.Clamp(limit, 1, 10);
        var cities = await weatherProvider.SearchCitiesAsync(name, clampedLimit, cancellationToken);
        return TypedResults.Ok(cities);
    }
}
