using System.ComponentModel.DataAnnotations;

namespace AzureFirst
{
    public class WeatherForecastDto
    {
        public int Id { get; set; }

        [Required]
        [Range(-40, 45)]
        public int TemperatureC { get; set; }

        [Required]
        public string? Summary { get; set; }
    }
}
