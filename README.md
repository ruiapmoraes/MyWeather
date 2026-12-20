🇺🇸 **English** | 🇧🇷 [Português](README.pt-BR.md)

# MyWeather (.NET 11 + Minimal API + Blazor)

A portfolio web application that displays a **7-day temperature forecast** for any searched city, district, or point of interest, or by clicking anywhere on an interactive map.

## Preview

![7-day forecast in São Paulo](docs/images/preview-sao-paulo.jpg)

![Map click identifying location in Argentina](docs/images/preview-terra-do-fogo.jpg)

## Architecture Highlights
- **Zero API keys required:** uses [Open-Meteo](https://open-meteo.com/) for weather forecasting and geocoding, [Nominatim (OpenStreetMap)](https://nominatim.openstreetmap.org/) for reverse geocoding, and **Leaflet + OpenStreetMap** for the interactive map.
- **Decoupled entities:**
  - `MyWeather.Api` isolates external API models (`Infrastructure/OpenMeteo` and `Infrastructure/Nominatim`) from public endpoint contracts (`Models/`).
  - `MyWeather.Web` defines its own `ViewModels` and communicates with the Minimal API strictly over HTTP/JSON, with no shared project coupling.
- **Internationalization (`pt-BR` / `en-US`):** header language switcher backed by `.resx` resources in Blazor and `Accept-Language` propagation to the Minimal API.
- **Feature-organized Minimal API:** `CityEndpoints` and `WeatherEndpoints` with input validation (`TypedResults.ValidationProblem`), in-memory caching (`IMemoryCache`), built-in **Rate Limiting** (`429 Too Many Requests`), and OpenAPI.
- **Observability & Resilience:** OpenTelemetry distributed tracing, structured logging, custom cache/rate-limit metrics (`WeatherTelemetry`), and **Circuit Breaker + Retry** via `Microsoft.Extensions.Http.Resilience`.

## Repository Structure

```text
├── MyWeather.slnx
├── docs/images/             # Documentation screenshots
├── src/
│   ├── MyWeather.Api/       # Minimal API (.NET 11) + Open-Meteo / Nominatim + Cache + OpenAPI + CORS
│   ├── MyWeather.Web/       # Blazor Web App + Leaflet Map + 7-day SVG chart
│   └── MyWeather.Vue/       # Vue 3 + TypeScript + Pinia + Leaflet SPA
└── tests/
    └── MyWeather.Api.Tests/ # Unit tests with xUnit and mocked HttpMessageHandler
```

## Getting Started

1. Start the **Minimal API** (port `5106`):
   ```bash
   dotnet run --project src/MyWeather.Api
   ```
   - Development OpenAPI spec: `http://localhost:5106/openapi/v1.json`

2. Choose your frontend (or run both simultaneously):
   - **Blazor Web App** (port `5235`):
     ```bash
     dotnet run --project src/MyWeather.Web
     ```
   - **Vue 3 + Pinia SPA** (port `5173`):
     ```bash
     cd src/MyWeather.Vue
     npm install
     npm run dev
     ```

3. Run the **tests**:
   ```bash
   dotnet test
   ```

---

By **Rui De Moraes** • [github.com/ruiapmoraes](https://github.com/ruiapmoraes)
