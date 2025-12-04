using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherAPI.Controllers;
using WeatherAPI.Helpers;
using WeatherAPI.Models;
using WeatherAPI.Services;

namespace WeatherAPI.Tests
{
    public class WeatherControllerTests
    {
        private readonly Mock<IWeatherService> _weatherServiceMock = new();
        private readonly Mock<IRequestCounter> _counterMock = new();

        private WeatherController CreateController() =>
            new WeatherController(_weatherServiceMock.Object, _counterMock.Object);

        [Fact]
        public async Task GetWeather_ReturnsOkWithWeatherResponse()
        {
            // Arrange
            _counterMock.Setup(c => c.IncrementAndGet()).Returns(1);
            _weatherServiceMock.Setup(s => s.GetWeatherAsync(10, 20))
                .ReturnsAsync(new WeatherResultDto
                {
                    Temperature = 22,
                    WindSpeed = 15,
                    Condition = "Sunny",
                    Recommendation = "Don't forget to bring a hat"
                });

            var controller = CreateController();

            // Act
            var result = await controller.Get(10, 20);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var weather = Assert.IsType<WeatherResultDto>(okResult.Value);
            Assert.Equal(22, weather.Temperature);
            Assert.Equal("Sunny", weather.Condition);
            Assert.Equal("Don't forget to bring a hat", weather.Recommendation);
        }

        [Fact]
        public async Task GetWeather_Returns503OnFifthRequest()
        {
            // Arrange
            _counterMock.Setup(c => c.IncrementAndGet()).Returns(5);

            var controller = CreateController();

            // Act
            var result = await controller.Get(10, 20);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(503, objectResult.StatusCode);
        }

    }
}
