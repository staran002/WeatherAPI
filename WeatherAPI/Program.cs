using WeatherAPI.Configuration;
using WeatherAPI.Helpers;
using WeatherAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ApiKeysOptions>(
    builder.Configuration.GetSection("ApiKeys"));

// Add services to the container.
builder.Services.AddHttpClient<IWeatherService, WeatherService>();
builder.Services.AddSingleton<IRequestCounter, RequestCounter>();
builder.Services.AddScoped<IWeatherRecommendationService, WeatherRecommendationService>();


builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
