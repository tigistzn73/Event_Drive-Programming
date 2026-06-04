namespace MyApp.API.DTOs
{
    public class UpdateProfileDto
    {
        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }
    }
    public class ChangePasswordDto
    {
        public string CurrentPassword { get; set; }

        public string NewPassword { get; set; }
    }


    public class RestaurantDto
    {
        public string Name { get; set; }

        public string Address { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }
    }


    public class SystemSettingsDto
    {
        public string Language { get; set; }

        public string Theme { get; set; }

        public bool Notifications { get; set; }

        public string AutoLogout { get; set; }
    }



}



