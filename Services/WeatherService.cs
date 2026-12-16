using AzureWeatherWebApp.Models;
using System.Net.Http.Json;

namespace AzureWeatherWebApp.Services
{
    public class WeatherService (HttpClient http)
    {
        public string ApiBaseUrl => http.BaseAddress?.ToString().TrimEnd('/') ?? "Unknown URL";
        public async Task<(WeatherResponse? Current, List<DailyForecast>? Forecast)> GetWeatherDashboardAsync (double lat, double lon)
        {
            try
            {
                var currentTask = http.GetFromJsonAsync<WeatherResponse>($"/api/weather?lat={lat}&lon={lon}");

                var forecastTask = http.GetFromJsonAsync<List<DailyForecast>>($"/api/weather/forecast?lat={lat}&lon={lon}");

                await Task.WhenAll(currentTask, forecastTask);

                return (await currentTask, await forecastTask);
            }
            catch (HttpRequestException ex) when (ex.StatusCode is not null)
            {
                // API responded with error status.
                throw new ApplicationException($"Weather API returned HTTP {(int)ex.StatusCode} ({ex.StatusCode}).", ex);
            }
            catch (HttpRequestException ex)
            {
                // Network failure, CORS policy block, or offline API server.
                throw new ApplicationException($"Could not connect to Weather API at {ApiBaseUrl}. Ensure API service is running.", ex);
            }
        }

        public async Task<CityOption> SearchCityAsync(string query)
        {
            try
            {
                var city = await http.GetFromJsonAsync<CityOption>($"/api/weather/search?query={Uri.EscapeDataString(query)}");

                return city ?? throw new ApplicationException($"No results found for \"{query}\".");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                throw new ApplicationException($"Could not find a city matching \"{query}\".");
            }
            catch (HttpRequestException ex) when (ex.StatusCode is not null)
            {
                // API responded with error status.
                throw new ApplicationException($"Search API returned HTTP {(int)ex.StatusCode} ({ex.StatusCode}).", ex);
            }
            catch (HttpRequestException ex)
            {
                // Network failure, CORS policy block, or offline API server.
                throw new ApplicationException($"Could not connect to Weather API at {ApiBaseUrl}. Ensure API service is running.", ex);
            }
        }
    }
}
