using WeatherService.Core.Services;

string city = "London";

var service = new WeatherService.Core.Services.WeatherService(new WeatherClient());
var output = await service.GetWeatherAsync(city);
Console.WriteLine(output.Value);