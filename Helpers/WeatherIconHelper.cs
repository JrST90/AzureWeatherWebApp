namespace AzureWeatherWebApp.Helpers
{
    public static class WeatherIconHelper
    {
        // Function to map weather icon codes to corresponding emojis for display.
        public static string GetWeatherEmoji(int iconCode) => iconCode switch
        {
            1 or 2 or 3 => "☀️",
            4 or 5 or 6 => "⛅",
            7 or 8 => "☁️",
            11 => "🌫️",
            12 or 13 or 14 or 18 => "🌧️",
            15 or 16 or 17 => "⛈️",
            19 or 20 or 21 or 22 or 23 or 24 or 25 or 26 or 29 => "❄️",
            33 or 34 => "🌙",
            35 or 36 or 37 or 38 => "☁️",
            _ => "🌡️"
        };
    }
}
