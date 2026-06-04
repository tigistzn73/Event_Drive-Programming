using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyApp.API.DTOs;
using MyApp.DATA.Context;
// your DbContext
using System;
using System.Linq;

namespace MyApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Email.ToLower() == dto.Email.ToLower());

            if (user == null)
                return Unauthorized("User not found");

            if (!user.IsActive)
                return Unauthorized("User inactive");

            if (user.Password != dto.Password)
                return Unauthorized("Wrong password");

            if (!string.Equals(user.Role?.Trim(), dto.Role?.Trim(), StringComparison.OrdinalIgnoreCase))
                return Unauthorized("Invalid role");

            return Ok(user);
        }
    }
}