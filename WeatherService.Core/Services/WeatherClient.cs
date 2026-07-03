using WeatherService.Core.Interfaces;

namespace WeatherService.Core.Services
{
    public class WeatherClient : IWeatherClient
    {
        public async Task<string> GetWeatherJsonAsync(string city)
        {
            // Simulate a short network delay (e.g. API call)
            await Task.Delay(800); // 800ms delay

            var weatherData = new
            {
                City = city.Trim(),
                TemperatureCelsius = 14.5,
                Description = "Partly cloudy"
            };

            return System.Text.Json.JsonSerializer.Serialize(weatherData, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            });
        }
    }
}
