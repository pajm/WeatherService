# Weather Service API

Fetches weather data from external services and provides summarized weather reports. Includes client and service layers for robust weather data retrieval.

## Key Components
- **Client Layer**: `IWeatherClient` (weather fetch client interface)
- **Services**: `IWeatherService` (business logic), `WeatherClient` (HTTP client implementation), `WeatherService` (core service)
- **Models**: `WeatherSummary` (processed weather data), `Result<T>` (operation outcome)

## Functionality
- Fetches raw weather data from external APIs
- Processes raw data into simplified summaries
- Handles errors and edge cases gracefully
- Supports HTTP client configuration and retry policies
- Implements caching and rate limiting

## Usage
1. Configure weather API settings in configuration files
2. Register required services in dependency injection container
3. Use IWeatherService to retrieve weather data
4. Query WeatherSummary for processed weather information
5. Handle results through proper error checking