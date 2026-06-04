
using MyApp.API.DTOs;
namespace MyApp.API.Interfaces
{
    public interface IOrderService
    {


        // Create Order (from Cart)
        Task<OrderDto> CreateAsync(CreateOrderDto dto);

        Task<OrderDto> GetByIdAsync(int id);
        Task<IEnumerable<OrderDto>> GetAllAsync();

        Task<IEnumerable<OrderDto>> GetByStatusAsync(string status);

        // Kitchen Flow
        Task<bool> UpdateStatusAsync(UpdateOrderStatusDto dto);

        Task<IEnumerable<OrderDto>> GetIncomingOrdersAsync();
        Task<IEnumerable<OrderDto>> GetPreparingOrdersAsync();
        Task<IEnumerable<OrderDto>> GetReadyOrdersAsync();
      
       

        // Reports
        Task<IEnumerable<OrderDto>> GetCompletedOrdersAsync(DateTime date);
    }

}
