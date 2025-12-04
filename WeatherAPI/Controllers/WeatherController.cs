using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WeatherAPI.Helpers;
using WeatherAPI.Services;

namespace WeatherAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {

        private readonly IWeatherService _weatherService;
        private readonly IRequestCounter _requestCounter;


        public WeatherController(
        IWeatherService weatherService,
        IRequestCounter requestCounter)
        {
            _weatherService = weatherService;
            _requestCounter = requestCounter;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] double latitude, [FromQuery] double longitude)
        {
            int counter = _requestCounter.IncrementAndGet();

            // Every 5th request returns 503
            if (counter % 5 == 0)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable,
                    new { message = "Simulated upstream failure" });
            }

            var weather = await _weatherService.GetWeatherAsync(latitude, longitude);
            return Ok(weather);
        }
    }
}
