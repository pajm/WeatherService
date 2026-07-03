using WeatherService.Core.Models;

namespace WeatherService.Core.Interfaces
{
    public interface IWeatherService
    {
        Task<Result<WeatherSummary>> GetWeatherAsync(string city);
    }
}
