using System.Net;
using System.Text;
using Microsoft.Extensions.Caching.Memory;
using MyWeather.Api.Infrastructure.Nominatim;

namespace MyWeather.Api.Tests;

public class NominatimClientTests
{
    [Fact]
    public async Task GetCityByCoordinatesAsync_ReturnsMappedCity_AndCachesResult()
    {
        const string json = """
        {
          "place_id": 123456,
          "lat": "-23.4543",
          "lon": "-46.5337",
          "name": "Guarulhos",
          "address": {
            "city": "Guarulhos",
            "state": "São Paulo",
            "country": "Brasil"
          }
        }
        """;

        var handler = new StubHttpMessageHandler(json);
        using var httpClient = new HttpClient(handler);
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = new NominatimClient(httpClient, cache);

        var first = await client.GetCityByCoordinatesAsync(-23.48, -46.55);
        var second = await client.GetCityByCoordinatesAsync(-23.48, -46.55);

        Assert.NotNull(first);
        Assert.Equal("Guarulhos", first.Name);
        Assert.Equal("São Paulo", first.Region);
        Assert.Equal("Brasil", first.Country);
        Assert.NotNull(second);
        Assert.Equal(1, handler.CallCount);
    }

    private sealed class StubHttpMessageHandler(string responseJson) : HttpMessageHandler
    {
        public int CallCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            CallCount++;
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            };
            return Task.FromResult(response);
        }
    }
}
