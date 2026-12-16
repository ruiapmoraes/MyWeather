using MyWeather.Api.Endpoints;
using MyWeather.Api.Infrastructure.Nominatim;
using MyWeather.Api.Infrastructure.OpenMeteo;
using MyWeather.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddLocalization();
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<IWeatherProvider, OpenMeteoClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddHttpClient<IReverseGeocodingProvider, NominatimClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

var supportedCultures = new[] { "pt-BR", "en-US", "pt", "en" };
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture("pt-BR")
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures));

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
    .WithTags("Health")
    .WithName("HealthCheck");

app.MapCityEndpoints();
app.MapWeatherEndpoints();

app.Run();

public partial class Program;
