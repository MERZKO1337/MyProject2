using Microsoft.AspNetCore.Mvc;

namespace НАКАЗАНИЕ.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static List<String> Summaries = new()
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll(int? sortStrategy)
        {
           
            if (sortStrategy.HasValue)
            {
                switch (sortStrategy.Value)
                {
                    case 1:
                        return Ok(Summaries.OrderBy(x => x).ToList());
                    case -1:
                        return Ok(Summaries.OrderByDescending(x => x).ToList());
                    default:
                        return BadRequest("поменяйте значение для sortStrategy");
                }
            }

            return Ok(Summaries);
        }


        [HttpGet("{index}")]
        public IActionResult GetByIndex(int index)
        {
         
            if (index < 0 || index >= Summaries.Count)
            {
                return BadRequest("Такой индекс неверный");
            }

            return Ok(Summaries[index]);
        }


        [HttpGet("find-by-name")]
        public IActionResult GetCountByName(string name)
        {
           
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest("Заполните Имя");
            }

            int count = Summaries.Count(x => x.Equals(name, StringComparison.OrdinalIgnoreCase));
            return Ok(count);
        }

        [HttpPost]
        public IActionResult Add(string name)
        {
            
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest("Заполните Имя");
            }

            Summaries.Add(name);
            return Ok();
        }

        [HttpPut]
        public IActionResult Update(int index, string name)
        {
            if (index < 0 || index >= Summaries.Count)
            {
                return BadRequest("Такой индекс неверный");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest("Заполните Имя");
            }

            Summaries[index] = name;
            return Ok();
        }

        [HttpDelete]
        public IActionResult Delete(int index)
        {
            Summaries.RemoveAt(index);
            return Ok();
        }
    }
}
