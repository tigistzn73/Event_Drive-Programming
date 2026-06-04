using MyApp.API.DTOs;
namespace MyApp.API.Interfaces
{
    public interface IDeliveryService
    {

        Task<bool> AssignAsync(AssignDeliveryDto dto);

        Task<IEnumerable<DeliveryDto>> GetAssignedOrdersAsync(int riderId);
        Task<IEnumerable<DeliveryDto>> GetPickedUpOrdersAsync(int riderId);
        Task<IEnumerable<DeliveryDto>> GetOnTheWayOrdersAsync(int riderId);

        Task<bool> MarkPickedUpAsync(int orderId);
        Task<bool> MarkOnTheWayAsync(int orderId);
        Task<bool> MarkDeliveredAsync(int orderId);
    }
}
