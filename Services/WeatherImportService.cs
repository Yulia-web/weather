using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using weather.DTO;
using weather.DTO.Entites;
using weather.DTO.Interfaces;

namespace weather.Services
{
    public class WeatherImportService : IWeatherImportService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly WeatherDbContext _dbContext;

        public WeatherImportService(IHttpClientFactory httpClientFactory, WeatherDbContext dbContext)
        {
            _httpClientFactory = httpClientFactory;
            _dbContext = dbContext;
        }

        //Парсить JSON у модель WeatherData.
        public async Task FetchAndSaveWeatherAsync(string city)
        {
            try
            {
                // 1. Шукаємо або створюємо місто
                var location = await _dbContext.WeatherLocations
                    .FirstOrDefaultAsync(l => l.Address == city);

                if (location == null)
                {
                    location = new WeatherLocation
                    {
                        Address = city,
                        Latitude = 50.75M,
                        Longitude = 25.3358M,
                        TimeZone = "Europe/Kyiv"
                    };
                    _dbContext.WeatherLocations.Add(location);
                    await _dbContext.SaveChangesAsync();
                }

                // 2. Отримуємо дані з API
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(
                    $"https://weather.visualcrossing.com/VisualCrossingWebServices/rest/services/timeline/{city}?unitGroup=metric&key=RBVCUV4VZFARFHUXT3L6WJFL2&contentType=json"
                );

                if (!response.IsSuccessStatusCode)
                    return;

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                // 3. Парсимо дні
                if (!doc.RootElement.TryGetProperty("days", out var daysElement))
                    return;

                foreach (var day in daysElement.EnumerateArray())
                {
                    var date = DateTime.Parse(day.GetProperty("datetime").GetString());
                    var sunrise = TimeOnly.Parse(day.GetProperty("sunrise").GetString());
                    var sunset = TimeOnly.Parse(day.GetProperty("sunset").GetString());

                    // 4. Перевірка на наявність годин
                    if (!day.TryGetProperty("hours", out var hoursElement))
                        continue;

                    foreach (var hour in hoursElement.EnumerateArray())
                    {
                        var hourTime = TimeOnly.Parse(hour.GetProperty("datetime").GetString());

                        bool exists = await _dbContext.WeatherDatas
                            .AnyAsync(w => w.LocationId == location.Id &&
                                           w.Date == date &&
                                           w.Hour == hourTime);

                        if (exists)
                            continue; // пропускаємо, якщо вже є такий запис

                        var weatherData = new WeatherData
                        {
                            LocationId = location.Id,
                            Date = date,
                            Hour = hourTime,
                            Temperature = hour.GetProperty("temp").GetDecimal(),
                            FeelsLikeTemperature = hour.GetProperty("feelslike").GetDecimal(),
                            Humidity = hour.GetProperty("humidity").GetDecimal(),
                            WindSpeed = hour.GetProperty("windspeed").GetDecimal(),
                            WindDirection = (int)Math.Round(hour.GetProperty("winddir").GetDecimal()),
                            PrecipitationProbability = hour.TryGetProperty("precipprob", out var precip)
                                ? precip.GetDecimal()
                                : (decimal?)null,
                            Condition = hour.GetProperty("conditions").GetString(),
                            Sunrise = sunrise,
                            Sunset = sunset
                        };

                        _dbContext.WeatherDatas.Add(weatherData);
                    }

                }

                // 5. Зберігаємо в БД
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex}");
            }
        }


        //Зберігає дані в БД (через WeatherDbContext).
        public Task<WeatherData> FetchWeatherAsync(string city)
        {
            throw new NotImplementedException();
        }

        //Комбінує два попередні методи: бере дані з API і одразу записує у БД.
        public Task FetchAndSaveAsync(string city)
        {
            throw new NotImplementedException();
        }

        public Task SaveWeatherAsync(WeatherData data)
        {
            throw new NotImplementedException();
        }
    }
}
