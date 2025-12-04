namespace WeatherAPI.Models
{
    public class WeatherResultDto
    {
        public double Temperature { get; set; }
        public double WindSpeed { get; set; }
        public string Condition { get; set; } = string.Empty;
        public string Recommendation { get; set; } = string.Empty;
    }
}
