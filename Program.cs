using AzureWeatherWebApp.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace AzureWeatherWebApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            var apiBaseUrl = builder.Configuration["WeatherApi:BaseUrl"]
                ?? throw new InvalidOperationException("WeatherApi:BaseUrl is missing from appsettings.json.");

            // Point HttpClient at the running AzureWeatherApi backend.
            builder.Services.AddScoped(Span => new HttpClient
            {
                BaseAddress = new Uri(apiBaseUrl)
            });

            // Register WeatherService to the applications scope.
            builder.Services.AddScoped<WeatherService>();

            await builder.Build().RunAsync();
        }
    }
}
