using Microsoft.EntityFrameworkCore;

namespace AzureFirst
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        public DbSet<WeatherForecast> WeatherForecasts { get; set; }
    }
}