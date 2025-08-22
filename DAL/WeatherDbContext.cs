using Microsoft.EntityFrameworkCore;
using weather.DTO.Entites;


namespace weather.DTO
{
    public class WeatherDbContext : DbContext
    {
        public DbSet<WeatherLocation> WeatherLocations { get; set; }
        public DbSet<WeatherData> WeatherDatas { get; set; }

        public WeatherDbContext(DbContextOptions<WeatherDbContext> options) : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WeatherData>()
                .HasOne(w => w.Location)               // WeatherData має одне місто
                .WithMany(l => l.WeatherRecords)       // У міста може бути багато записів погоди
                .HasForeignKey(w => w.LocationId)      // Зовнішній ключ
                .OnDelete(DeleteBehavior.Cascade);     // Якщо місто видаляється — видаляється і його погода
        }

    }
}
