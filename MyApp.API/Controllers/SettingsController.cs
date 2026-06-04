using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyApp.API.DTOs;

namespace MyApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        [HttpPut]
        public IActionResult UpdateSettings(
          SystemSettingsDto dto)
        {
            return Ok(true);
        }
    }
}
