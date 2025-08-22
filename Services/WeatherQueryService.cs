using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using weather.DAL.DTO;
using weather.DTO;
using weather.DTO.Entites;
using weather.DTO.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace weather.Services
{
    public class WeatherQueryService : IWeatherQueryService
    {
        private readonly WeatherDbContext _dbContext;
        private readonly IMapper _mapper;
        public WeatherQueryService(WeatherDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<List<WeatherDayDto>> GetWeather()
        { 
            var data = await _dbContext.WeatherDatas.ToListAsync();

            return _mapper.Map<List<WeatherDayDto>>(data);
        }

        // Повертає погоду за конкретну годину.
        public async Task<WeatherDayDto?> GetWeatherByDateAndHourAsync(DateTime date, TimeOnly hour)
        {
            var data = await _dbContext.WeatherDatas
                .Where(w => w.Date == date && w.Hour == hour)
                .FirstOrDefaultAsync();

            return _mapper.Map<WeatherDayDto>(data);
        }

        // Повертає всі години погоди за конкретну дату.
        public async Task<List<WeatherHourDto>> GetWeatherByDateAsync(DateTime date)
        {
            // date is valid
            // throw 400
            var data = await _dbContext.WeatherDatas
                    .Where(w => w.Date == date.Date)
                    .ToListAsync();

            return _mapper.Map<List<WeatherHourDto>>(data);
        }

        // Повертає історію за останні кілька днів.
        public async Task<List<WeatherDayDto>> GetWeatherForLastDaysAsync(int days)
        {
            var today = DateTime.UtcNow.Date;
            var endDate = today.AddDays(days).AddDays(1).AddTicks(-1); // останній момент 5-го дня

            var data = await _dbContext.WeatherDatas
                .Where(w => w.Date >= today && w.Date <= endDate)
            .ToListAsync();

            return _mapper.Map<List<WeatherDayDto>>(data);
        }
    }
}
