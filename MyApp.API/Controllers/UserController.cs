using Microsoft.AspNetCore.Mvc;
using MyApp.API.DTOs;
using MyApp.API.Interfaces;

namespace MyApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
      


        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<IActionResult> Create(
            CreateUserDto dto)
        {
            var result =
                await _service.CreateAsync(dto);

            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update(
            UpdateUserDto dto)
        {
            var result =
                await _service.UpdateAsync(dto);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(
            int id)
        {
            var result =
                await _service.DeleteAsync(id);

            return Ok(result);
        }

 

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users =
                await _service.GetAllAsync();

            return Ok(users);
        }

   

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(
            int id)
        {
            var user =
                await _service.GetByIdAsync(id);

            return Ok(user);
        }


        [HttpGet("role/{role}")]
        public async Task<IActionResult> GetByRole(
            string role)
        {
            var users =
                await _service.GetByRoleAsync(role);

            return Ok(users);
        }

    

        [HttpGet("profile/{id}")]
        public IActionResult GetProfile(
            int id)
        {
            var user = new
            {
                Id = id,
                FullName = "Admin User",
                Email = "admin@gmail.com",
                Phone = "0912345678"
            };

            return Ok(user);
        }

        // =========================================
        // UPDATE PROFILE
        // =========================================

        [HttpPut("profile/{id}")]
        public IActionResult UpdateProfile(
            int id,
            UpdateProfileDto dto)
        {
            return Ok(true);
        }

        // =========================================
        // CHANGE PASSWORD
        // =========================================

        [HttpPut("change-password")]
        public IActionResult ChangePassword(
            ChangePasswordDto dto)
        {
            return Ok(true);
        }
    }
}