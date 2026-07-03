using System.Text.Json;
using WeatherService.Core.Interfaces;
using WeatherService.Core.Models;

namespace WeatherService.Core.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly IWeatherClient _weatherClient;
        public WeatherService(IWeatherClient weatherClient)
        {
            _weatherClient = weatherClient;
        }

        public async Task<Result<WeatherSummary>> GetWeatherAsync(string city)
        {
            if (string.IsNullOrWhiteSpace(city)) { return Result<WeatherSummary>.Fail("City is null"); }

            var data = JsonSerializer.Deserialize<WeatherSummary>(await _weatherClient.GetWeatherJsonAsync(city));

            if (data == null) return Result<WeatherSummary>.Fail("Data can't be deserialized");

            return Result<WeatherSummary>.Ok(data);
        }
    }
}
