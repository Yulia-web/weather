using AutoMapper;
using weather.DAL.DTO;
using weather.DTO.Entites;

namespace weather.DAL.Mapping
{
    public class WeatherProfile : Profile
    {
        public WeatherProfile()
        {
            CreateMap<WeatherData, WeatherHourDto>();
                
            CreateMap<WeatherData, WeatherDayDto>();

        }
    }
}
