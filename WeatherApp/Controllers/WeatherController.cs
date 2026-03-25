using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi;
using WeatherApp.Services;

namespace WeatherApp.Controllers
{
    public class WeatherController : ControllerBase
    {
        private readonly WeatherService _weatherService;

        public WeatherController(WeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        [HttpGet("/api/weather/moscow")]
        public async Task<ActionResult> GetMoscowWeather()
        {
            var data = await _weatherService.GetMoscowForecastAsync();
            if (data == null) return NotFound(new { error = "Unable to fetch weather data" });

            var now = DateTime.Now;
            var allHours = data.Forecast.Days?.SelectMany(d => d.Hours).ToList() ?? new List<Models.HourDetails>();
            var filteredHours = allHours.Where(h => DateTime.TryParse(h.Time, out _) && DateTime.Parse(h.Time) >= now).ToList();

            return Ok(new
            {
                current = data.Current,
                hourly = filteredHours,
                daily = data.Forecast.Days ?? new List<Models.ForecastDay>()
            });
        }
    }
}
