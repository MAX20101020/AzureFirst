using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AzureFirst.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {

        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly AppDbContext _db;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, AppDbContext dbContext)
        {
            _logger = logger;
            _db = dbContext;
        }

        [HttpGet("Random")]
        public IEnumerable<WeatherForecast> GetRandom()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("WeatherForecasts")]
        public async Task<IActionResult> Get()
        {
            var forecasts = await _db.WeatherForecasts.ToListAsync();
            return Ok(forecasts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _db.WeatherForecasts.FirstAsync(x => x.Id == id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Post(WeatherForecastDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (!Summaries.Contains(dto.Summary)) return BadRequest("Invalid summary");

            var forecast = new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now),
                TemperatureC = dto.TemperatureC,
                Summary = dto.Summary
            };

            _db.WeatherForecasts.Add(forecast);
            await _db.SaveChangesAsync();
            return Ok(forecast);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _db.WeatherForecasts.FirstAsync(x => x.Id == id);
            if (result == null) return NotFound();
            _db.WeatherForecasts.Remove(result);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
