using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace MyWeather.Api.Observability;

internal static class WeatherTelemetry
{
    public const string ServiceName = "MyWeather.Api";

    public static readonly ActivitySource ActivitySource = new(ServiceName);
    public static readonly Meter Meter = new(ServiceName);

    public static readonly Counter<long> CacheHits =
        Meter.CreateCounter<long>("myweather.cache.hits", description: "Number of cache hits");

    public static readonly Counter<long> CacheMisses =
        Meter.CreateCounter<long>("myweather.cache.misses", description: "Number of cache misses");

    public static readonly Counter<long> RateLimitedRequests =
        Meter.CreateCounter<long>("myweather.ratelimit.rejected", description: "Number of rejected requests due to rate limiting");
}
