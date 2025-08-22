using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using weather.DTO.Interfaces;
using weather.Services;

namespace weather.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherImportServiceController : ControllerBase
    {
        private readonly WeatherImportService _weatherImportService;

        public WeatherImportServiceController(WeatherImportService weatherImportService)
        {
            _weatherImportService = weatherImportService;
        }

        [HttpPost("fetch")]
        public async Task<IActionResult> FetchWeather([FromQuery] string city)
        {
            await _weatherImportService.FetchAndSaveWeatherAsync(city);
            return Ok();
        }
    }
}
