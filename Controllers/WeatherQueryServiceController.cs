using Fall.Core.BaseModels;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Globalization;
using weather.DAL.DTO;
using weather.DTO.Entites;
using weather.DTO.Interfaces;
using weather.Migrations;
using weather.Services;

namespace weather.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherQueryServiceController : ControllerBase
    {
        private readonly IWeatherQueryService _weatherQueryService;

        public WeatherQueryServiceController(IWeatherQueryService weatherQueryService)
        {
            _weatherQueryService = weatherQueryService;
        }
        /// <summary>
        /// 
        /// </summary>
        /// 
        /// <returns>Отримаємо перелік усіх наявних записів про погоду</returns>
        [HttpGet(nameof(GetWeather))]
        [ProducesResponseType(typeof(IEnumerable<WeatherDayDto>), 200)]

        public async Task<IActionResult> GetWeather()
        {
            var data = await _weatherQueryService.GetWeather();
            return Ok(data);
        }


        /// <summary>
        ///  Використовуйте yyyy-MM-dd HH:mm
        /// </summary>
        /// <param name = "date" > dd:MM:yyyy  HH:mm</param>
        /// <returns></returns>
        [HttpGet(nameof(GetWeatherByDayAndHour))]
        [ProducesResponseType(typeof(IEnumerable<WeatherDayDto>), 200)]
        public async Task<ActionResult> GetWeatherByDayAndHour([FromQuery, SwaggerParameter("Дата у форматі yyyy-MM-dd HH:mm", Required = true)] string date)
        {
            if (DateTime.TryParseExact(date, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateTime))
            {
                DateTime datePart = dateTime.Date;
                TimeOnly hourPart = new TimeOnly(dateTime.Hour, 0, 0);

                var data = await _weatherQueryService.GetWeatherByDateAndHourAsync(datePart, hourPart);
                return Ok(data);
            }
            else
            {
                return BadRequest("Неправильний формат дати. Використовуйте yyyy-MM-dd HH:mm.");
            }
        }

        /// <summary>
        ///  Використовуйте yyyy-MM-dd
        /// </summary>
        /// <param name = "date" > dd:MM:yyyy</param>
        /// <returns></returns>
        [HttpGet(nameof(GetWeatherByDateAsync))]
        [ProducesResponseType(typeof(IEnumerable<WeatherHourDto>), 200)]
        public async Task<IActionResult> GetWeatherByDateAsync([FromQuery, SwaggerParameter("Дата у форматі yyyy-MM-dd", Required = true)] string date)
        {
            if (DateTime.TryParseExact(date, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateTime))
            {
                var data = await _weatherQueryService.GetWeatherByDateAsync(dateTime);
                return Ok(data);
            }
            else
            {
                return BadRequest("Неправильний формат дати. Використовуйте yyyy-MM-dd.");
            }
        }


        /// <summary>
        ///  Введіть кількість днів щоб отримати проміжок
        /// </summary>
        /// <param name="days">Ціле число, кількість днів для вибірки погоди</param>
        /// <returns>Список погодних даних за зазначену кількість днів</returns>
        [HttpGet(nameof(GetWeatherForLastDaysAsync))]
        [ProducesResponseType(typeof(IEnumerable<WeatherDayDto>), 200)]
        public async Task<ActionResult> GetWeatherForLastDaysAsync([FromQuery] int days)
        {
            var data = await _weatherQueryService.GetWeatherForLastDaysAsync(days);
            return Ok(data);
        }

    }
}
