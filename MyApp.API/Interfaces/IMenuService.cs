using MyApp.API.DTOs;
namespace MyApp.API.Interfaces
{
    public interface IMenuService
    {
        Task<MenuItemDto> CreateAsync(CreateMenuItemDto dto);
        Task<MenuItemDto> UpdateAsync(UpdateMenuItemDto dto);

        Task<bool> DeleteAsync(int id);

        Task<MenuItemDto> GetByIdAsync(int id);
        Task<IEnumerable<MenuItemDto>> GetAllAsync();

        Task<IEnumerable<MenuItemDto>> GetByCategoryAsync(int categoryId);

        Task<bool> SetAvailabilityAsync(int id, bool isAvailable);
    }
}
