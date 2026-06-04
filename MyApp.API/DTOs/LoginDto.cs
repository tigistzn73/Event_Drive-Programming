public class LoginDto
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string Role { get; set; }
}
namespace MyApp.API.DTOs
{
    public class LoginResponseDto
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Role { get; set; }

        public string Token { get; set; }
    }
}