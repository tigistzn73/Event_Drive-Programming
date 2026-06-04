
using Microsoft.EntityFrameworkCore;
using MyApp.API.DTOs;
using MyApp.API.Interfaces;
using MyApp.DATA.Context;

namespace MyApp.API.Service
{
    public class DashboardService: IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<KitchenDashboardDto> GetKitchenDashboardAsync()
        {
            return new KitchenDashboardDto
            {
                IncomingOrders = await _context.Orders.CountAsync(x => x.Status == "Pending"),
                Preparing = await _context.Orders.CountAsync(x => x.Status == "Preparing"),
                Ready = await _context.Orders.CountAsync(x => x.Status == "Ready"),
                CompletedToday = await _context.Orders.CountAsync(x =>
                    x.Status == "Delivered" && x.OrderTime.Date == DateTime.Today)
            };
        }

        public async Task<DeliveryDashboardDto> GetDeliveryDashboardAsync()
        {
            return new DeliveryDashboardDto
            {
                Assigned = await _context.Deliveries.CountAsync(x => x.Status == "Assigned"),
                PickedUp = await _context.Deliveries.CountAsync(x => x.Status == "PickedUp"),
                OnTheWay = await _context.Deliveries.CountAsync(x => x.Status == "OnTheWay"),
                DeliveredToday = await _context.Deliveries.CountAsync(x =>
                    x.Status == "Delivered" && x.DeliveredAt.Value.Date == DateTime.Today)
            };
        }

        public async Task<object> GetAdminDashboardAsync()
        {
            var totalOrders = await _context.Orders.CountAsync();
            var totalRevenue = await _context.Payments.SumAsync(x => x.Amount);

            return new
            {
                TotalOrders = totalOrders,
                Revenue = totalRevenue,
                Users = await _context.Users.CountAsync()
            };
        }
    }
}
