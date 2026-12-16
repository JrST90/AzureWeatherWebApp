using AzureWeatherWebApp.Models;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace AzureWeatherWebApp.Services
{
    public class WeatherService (HttpClient http)
    {
        public async Task<(WeatherResponse? Current, List<DailyForecast>? Forecast)> GetWeatherDashboardAsync (double lat, double lon)
        {
            var currentTask = http.GetFromJsonAsync<WeatherResponse>($"/api/weather?lat={lat}&lon={lon}");

            var forecastTask = http.GetFromJsonAsync<List<DailyForecast>>($"/api/weather/forecast?lat={lat}&lon={lon}");

            await Task.WhenAll(currentTask, forecastTask);

            return (await currentTask, await forecastTask);
        }
    }
}
