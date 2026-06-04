using MyApp.DATA.Entities;

namespace MyApp.API.DTOs
{
    public class CreateUserDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }

        public string Role { get; set; } // Admin, Kitchen, Delivery

        public bool IsActive { get; set; }
    }

    public class UpdateUserDto
    {
        public int Id { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public string Role { get; set; }
        public bool IsActive { get; set; }
    }
    public class UserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
    }
    public class LoginDto
    {
        public string Email { get; set; }   // mapped from Username
        public string Password { get; set; }
        public string Role { get; set; }
    }

}
