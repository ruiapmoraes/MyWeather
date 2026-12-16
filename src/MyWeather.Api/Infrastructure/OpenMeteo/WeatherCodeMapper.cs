namespace MyWeather.Api.Infrastructure.OpenMeteo;

internal static class WeatherCodeMapper
{
    public static string GetDescription(int code, string language = "pt")
    {
        var isEnglish = string.Equals(language, "en", StringComparison.OrdinalIgnoreCase);

        return code switch
        {
            0 => isEnglish ? "Clear sky" : "Céu limpo",
            1 => isEnglish ? "Mainly clear" : "Predominantemente limpo",
            2 => isEnglish ? "Partly cloudy" : "Parcialmente nublado",
            3 => isEnglish ? "Overcast" : "Nublado",
            45 or 48 => isEnglish ? "Fog" : "Nevoeiro",
            51 or 53 or 55 => isEnglish ? "Drizzle" : "Garoa",
            56 or 57 => isEnglish ? "Freezing drizzle" : "Garoa congelante",
            61 or 63 or 65 => isEnglish ? "Rain" : "Chuva",
            66 or 67 => isEnglish ? "Freezing rain" : "Chuva congelante",
            71 or 73 or 75 or 77 => isEnglish ? "Snow" : "Neve",
            80 or 81 or 82 => isEnglish ? "Rain showers" : "Pancadas de chuva",
            85 or 86 => isEnglish ? "Snow showers" : "Pancadas de neve",
            95 => isEnglish ? "Thunderstorm" : "Trovoada",
            96 or 99 => isEnglish ? "Thunderstorm with hail" : "Trovoada com granizo",
            _ => isEnglish ? "Variable conditions" : "Condição variável"
        };
    }
}
