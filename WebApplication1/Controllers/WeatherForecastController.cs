using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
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

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
        [HttpGet("Hello")]
        public IActionResult GetHello([FromQuery] string? name, string? age)
        {
            return Ok("Hello, " + name + " - " + age);
        }
        [HttpGet("Hello/{name}")]
        public IActionResult GetHell2o(string name)
        {
            return Ok(new { name = name });
        }

        [HttpPost("Hello")]
        public IActionResult PostHello([FromBody] CreateStudentRequest dto)
        {
            return Ok(new { data = $"{dto.FirstName}{dto.LastName} - {dto.Course}" });
        }
        [HttpPut("Hello")]
        public IActionResult PutHello([FromBody] UpdateStudentRequest dto)
        {
            return Ok(new { data = $"{dto.FirstName}{dto.LastName} - {dto.Course}" });
        }
        [HttpDelete("Hello/{name}")]
        public IActionResult DeleteHello(string name)
        {
            return Ok(new { deletedName = name });
        }
    }
}