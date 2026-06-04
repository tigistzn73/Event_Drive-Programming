using MyApp.API.DTOs;

namespace MyApp.API.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> CreateAsync(CreateUserDto dto);
        Task<UserDto?> UpdateAsync(UpdateUserDto dto);
        Task<bool> DeleteAsync(int id);

        Task<UserDto?> GetByIdAsync(int id);
        Task<IEnumerable<UserDto>> GetAllAsync();

        Task<IEnumerable<UserDto>> GetByRoleAsync(string role);

        Task<bool> ActivateAsync(int id);
        Task<bool> DeactivateAsync(int id);

        // ✅ FIXED LOGIN
        Task<UserDto?> LoginAsync(LoginDto dto);
    }
}