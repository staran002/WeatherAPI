namespace WeatherAPI.Services
{
    public class WeatherRecommendationService : IWeatherRecommendationService
    {
        public string GetRecommendation(string condition, double temperatureCelsius)
        {
            condition = condition.ToLowerInvariant();

            // On a sunny day you should return "Don't forget to bring a hat".
            if (condition.Contains("sun"))
                return "Don't forget to bring a hat";

            //If it’s over 25°C you should return "It’s a great day for a swim".
            if (temperatureCelsius > 25)
                return "It’s a great day for a swim";

            //If it’s less than 15°C and either raining or snowing you should return "Don't forget to bring a coat".
            if (temperatureCelsius < 15 &&
                (condition.Contains("rain") || condition.Contains("snow")))
            {
                return "Don't forget to bring a coat";
            }

            //If it’s raining you should return "Don’t forget the umbrella".
            if (condition.Contains("rain"))
                return "Don’t forget the umbrella";

            return "";
        }

    }

    public interface IWeatherRecommendationService
    {
        string GetRecommendation(string condition, double temperatureCelsius);
    }
}
