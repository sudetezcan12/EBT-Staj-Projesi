using Application.Abstuct;
using Domain.Entitiys;
using Microsoft.AspNetCore.Mvc;
using Persistence.Repository;

namespace API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public WeatherForecastController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IActionResult Get()
        {
            var User = _userRepository.getall();

           
            return Ok(User);

        }
    }
}
