using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherAPI.Services;

namespace WeatherAPI.Tests
{
    public class WeatherRecommendationServiceTests
    {
        private readonly WeatherRecommendationService _service = new();

        [Theory]
        [InlineData("Sunny", 20, "Don't forget to bring a hat")]
        [InlineData("Clear", 30, "It’s a great day for a swim")]
        [InlineData("Rainy", 10, "Don't forget to bring a coat")]
        [InlineData("Snowing", 5, "Don't forget to bring a coat")]
        [InlineData("Rainy", 20, "Don’t forget the umbrella")]
        [InlineData("Clouds", 20, "")]
        public void GetRecommendation_ReturnsCorrectMessage(string condition, double temp, string expected)
        {
            var result = _service.GetRecommendation(condition, temp);
            Assert.Equal(expected, result);
        }
    }
}
