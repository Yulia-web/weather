using weather.DAL.DTO;
using weather.DTO.Entites;

namespace weather.DTO.Interfaces
{
    public interface IWeatherQueryService // для читання даних з БД
    {
        Task<List<WeatherDayDto>> GetWeather();
        Task<List<WeatherHourDto>> GetWeatherByDateAsync(DateTime date); // Повертає всі години погоди за конкретну дату.
        Task<WeatherDayDto?> GetWeatherByDateAndHourAsync(DateTime date, TimeOnly hour); // Повертає погоду за конкретну годину.
        Task<List<WeatherDayDto>> GetWeatherForLastDaysAsync(int days); // Повертає історію за останні кілька днів.
    }
}
