using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyApp.API.DTOs;

namespace MyApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantController : ControllerBase
    {

        // =====================================

        [HttpGet]
        public IActionResult GetRestaurant()
        {
            RestaurantDto dto =
                new RestaurantDto
                {
                    Name = "Tasty Bite",
                    Address = "Addis Ababa",
                    Phone = "0911111111",
                    Email = "restaurant@gmail.com"
                };

            return Ok(dto);
        }

        // =====================================
        // UPDATE RESTAURANT
        // =====================================

        [HttpPut]
        public IActionResult UpdateRestaurant(
            RestaurantDto dto)
        {
            return Ok(true);
        }
    }
}
