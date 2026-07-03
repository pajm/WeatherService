namespace WeatherService.Core.Interfaces
{
    public interface IWeatherClient
    {
        Task<string> GetWeatherJsonAsync(string city);
    }
}
