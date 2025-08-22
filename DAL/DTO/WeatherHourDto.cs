using System.Text.Json.Serialization;

namespace weather.DAL.DTO
{
    public class WeatherHourDto
    {
        /// <summary>
        /// TImestamo
        /// sho we kare
        /// </summary>
        public TimeOnly Hour { get; set; } 
        public decimal Temperature { get; set; }
        [JsonIgnore]
        public string Condition { get; set; } = string.Empty;
    }

}
