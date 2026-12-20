using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using MyWeather.Api.Endpoints;
using MyWeather.Api.Infrastructure.Nominatim;
using MyWeather.Api.Infrastructure.OpenMeteo;
using MyWeather.Api.Observability;
using MyWeather.Api.Services;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddOpenTelemetry(logging =>
{
    logging.IncludeFormattedMessage = true;
    logging.IncludeScopes = true;
});

var otelBuilder = builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(WeatherTelemetry.ServiceName))
    .WithTracing(tracing => tracing
        .AddSource(WeatherTelemetry.ServiceName)
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation())
    .WithMetrics(metrics => metrics
        .AddMeter(WeatherTelemetry.ServiceName)
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation());

if (!string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
{
    otelBuilder.UseOtlpExporter();
}

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddLocalization();
builder.Services.AddMemoryCache();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:5173"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
    {
        WeatherTelemetry.RateLimitedRequests.Add(1);
        var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogWarning("Rate limit exceeded for IP {RemoteIp} on {Path}",
            context.HttpContext.Connection.RemoteIpAddress,
            context.HttpContext.Request.Path);

        var isEnglish = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("en", StringComparison.OrdinalIgnoreCase);
        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status429TooManyRequests,
            Title = isEnglish ? "Too many requests" : "Muitas requisições",
            Detail = isEnglish
                ? "Rate limit exceeded. Please wait a moment before trying again."
                : "Limite de requisições atingido. Aguarde um instante antes de tentar novamente."
        };

        context.HttpContext.Response.ContentType = "application/problem+json";
        await context.HttpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
    };

    options.AddPolicy("api", httpContext =>
    {
        var partitionKey = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 60,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 2,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst
            });
    });
});
builder.Services.AddHttpClient<IWeatherProvider, OpenMeteoClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(15);
}).AddStandardResilienceHandler();

builder.Services.AddHttpClient<IReverseGeocodingProvider, NominatimClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
}).AddStandardResilienceHandler();

var app = builder.Build();

var supportedCultures = new[] { "pt-BR", "en-US", "pt", "en" };
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture("pt-BR")
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures));

app.UseExceptionHandler();
app.UseCors("FrontendPolicy");
app.UseRateLimiter();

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
