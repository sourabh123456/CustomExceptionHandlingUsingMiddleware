using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace CustomExceptionDemo.Controllers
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
        public int Get()
        {
            string numberstr = "null";
            int parsernumber = int.Parse(numberstr);
            return parsernumber;
        }


        // GET api/user/firstname/lastname/address
        [HttpGet("{firstName}/{lastName}/{address}")]
        public string GetQuery(string id, string firstName, string lastName, string address)
        {
            int i = 0;
            int j = 10; 

            int restult = j / i; // This will cause a DivideByZeroException

            return $"{firstName}:{lastName}:{address}";
        }
    }
}
