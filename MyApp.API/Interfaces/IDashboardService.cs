using MyApp.API.DTOs;

namespace MyApp.API.Interfaces
{
    public interface IDashboardService
    {

        Task<KitchenDashboardDto> GetKitchenDashboardAsync();
        Task<DeliveryDashboardDto> GetDeliveryDashboardAsync();

        Task<object> GetAdminDashboardAsync();
    }
}
