using Microsoft.AspNetCore.Http.HttpResults;
using MyWeather.Api.Models;
using MyWeather.Api.Services;

namespace MyWeather.Api.Endpoints;

public static class WeatherEndpoints
{
    public static IEndpointRouteBuilder MapWeatherEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/weather")
            .WithTags("Weather")
            .RequireRateLimiting("api");

        group.MapGet("/forecast", GetWeeklyForecastAsync)
            .WithName("GetWeeklyForecast")
            .WithSummary("Retorna a projeção de temperatura para 7 dias com base em latitude e longitude.");

        return app;
    }

    private static async Task<Results<Ok<WeeklyForecastDto>, ValidationProblem, NotFound>> GetWeeklyForecastAsync(
        double lat,
        double lon,
        IWeatherProvider weatherProvider,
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

        var forecast = await weatherProvider.GetWeeklyForecastAsync(lat, lon, cancellationToken);
        return forecast is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(forecast);
    }
}
