using Microsoft.Extensions.Options;
using WeatherAPI.Configuration;
using WeatherAPI.Models;

namespace WeatherAPI.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly IWeatherRecommendationService _recommendationService;

        public WeatherService(
            HttpClient httpClient,
            IOptions<ApiKeysOptions> options,
            IWeatherRecommendationService recommendationService)
        {
            _httpClient = httpClient;
            _apiKey = options.Value.WeatherAPIKey;
            _recommendationService = recommendationService;
        }

        public async Task<WeatherResultDto> GetWeatherAsync(double latitude, double longitude)
        {
            string url = $"https://api.openweathermap.org/data/2.5/weather?lat={latitude}&lon={longitude}&appid={_apiKey}&units=metric";

            var response = await _httpClient.GetFromJsonAsync<WeatherResponse>(url);

            string condition = response.Weather.FirstOrDefault()?.Main ?? "Unknown";
            double temp = response.Main.Temp;
            double wind = response.Wind.Speed;

            string recommendation = _recommendationService.GetRecommendation(condition, temp);

            return new WeatherResultDto
            {
                Temperature = temp,
                WindSpeed = wind,
                Condition = condition,
                Recommendation = recommendation
            };
        }
    }

    public interface IWeatherService
    {
        Task<WeatherResultDto> GetWeatherAsync(double latitude, double longitude);
    }
}
