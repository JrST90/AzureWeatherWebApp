namespace AzureWeatherWebApp.Models
{
    public record WeatherResponse(
        string Condition,
        int IconCode,
        double Temperature,
        double FeelsLike,
        int Humidity,
        double WindSpeed
        );
}
