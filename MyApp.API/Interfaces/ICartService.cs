using MyApp.API.DTOs;
namespace MyApp.API.Interfaces
{
    public interface ICartService
    {

        Task<bool> AddToCartAsync(AddToCartDto dto);

        Task<bool> RemoveFromCartAsync(int userId, int menuItemId);

        Task<bool> ClearCartAsync(int userId);

        Task<CartDto> GetCartAsync(int userId);

        Task<bool> UpdateQuantityAsync(int userId, int menuItemId, int quantity);
    
}
}
