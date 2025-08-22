using weather.DTO.Entites;

namespace weather.DTO.Interfaces
{
    public interface IWeatherImportService // збереження погоди з API
    {
        Task FetchAndSaveWeatherAsync(string city); // Парсить JSON у модель WeatherData
        Task SaveWeatherAsync(WeatherData data); // Зберігає дані в БД (через WeatherDbContext).
        Task FetchAndSaveAsync(string city); //  Комбінує два попередні методи: бере дані з API і одразу записує у БД.
    }
}
