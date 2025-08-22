namespace weather.DTO.Entites
{
    public class WeatherData
    {
        public int Id { get; set; }
      
        // Зовнішній ключ
        public int LocationId { get; set; }
        public WeatherLocation Location { get; set; } // ід міста якому належить погода
       
        public DateTime Date { get; set; }
        public TimeOnly Hour {  get; set; }
        public decimal Temperature {  get; set; }
        public decimal FeelsLikeTemperature { get; set; }
        public decimal Humidity { get; set; } //  відносна вологість (%).
        public decimal WindSpeed {  get; set; }
        public int WindDirection { get; set; } // напрям вітру (можна зберігати градуси або як текст N/NE/E…).
        public decimal? PrecipitationProbability { get; set; } // ймовірність опадів (%).
        public string Condition { get; set; } //опис стану погоди ("Clear", "Cloudy", "Rain" тощо).
        public TimeOnly Sunrise { get; set; }
        public TimeOnly Sunset { get; set;}
    }
}
