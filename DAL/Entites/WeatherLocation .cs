namespace weather.DTO.Entites
{
    public class WeatherLocation
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string TimeZone { get; set; }

        // Зв'язок "один-до-багатьох"
        public ICollection<WeatherData> WeatherRecords { get; set; }
    }
}
