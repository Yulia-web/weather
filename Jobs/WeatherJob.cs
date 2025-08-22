using Quartz;
using weather.DTO.Interfaces;

namespace weather.Jobs
{
    public class WeatherJob : IJob
    {
        private readonly IWeatherImportService _weatherService;

        public WeatherJob(IWeatherImportService weatherService)
        {
            _weatherService = weatherService;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            await _weatherService.FetchAndSaveWeatherAsync("Lutsk");
        }
    }
}
