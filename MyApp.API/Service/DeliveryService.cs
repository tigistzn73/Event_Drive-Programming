using Microsoft.EntityFrameworkCore;
using MyApp.API.DTOs;
using MyApp.API.Interfaces;
using MyApp.DATA.Context;
using MyApp.DATA.Entities;

namespace MyApp.API.Service
{
    public class DeliveryService : IDeliveryService
    {
        private readonly AppDbContext _context;

        public DeliveryService(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Assign delivery to rider
        public async Task<bool> AssignAsync(AssignDeliveryDto dto)
        {
            var order = await _context.Orders.FindAsync(dto.OrderId);
            if (order == null)
                throw new Exception("Order not found");

            var rider = await _context.Users.FindAsync(dto.RiderId);
            if (rider == null)
                throw new Exception("Rider not found");

            var existing = await _context.Deliveries
                .FirstOrDefaultAsync(x => x.OrderId == dto.OrderId);

            if (existing != null)
                throw new Exception("Delivery already assigned");

            var delivery = new Delivery
            {
                OrderId = dto.OrderId,
                RiderId = dto.RiderId,
                Address = dto.Address,
                Status = "Assigned"
            };

            _context.Deliveries.Add(delivery);

            // Update order status
            order.Status = "OutForDelivery";

            await _context.SaveChangesAsync();
            return true;
        }

        // ✅ Mark picked up
        public async Task<bool> MarkPickedUpAsync(int orderId)
        {
            var d = await _context.Deliveries
                .FirstOrDefaultAsync(x => x.OrderId == orderId);

            if (d == null)
                throw new Exception("Delivery not found");

            d.Status = "PickedUp";
            d.PickedUpAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        // ✅ Mark on the way
        public async Task<bool> MarkOnTheWayAsync(int orderId)
        {
            var d = await _context.Deliveries
                .FirstOrDefaultAsync(x => x.OrderId == orderId);

            if (d == null)
                throw new Exception("Delivery not found");

            d.Status = "OnTheWay";

            await _context.SaveChangesAsync();
            return true;
        }

        // ✅ Mark delivered
        public async Task<bool> MarkDeliveredAsync(int orderId)
        {
            var d = await _context.Deliveries
                .FirstOrDefaultAsync(x => x.OrderId == orderId);

            if (d == null)
                throw new Exception("Delivery not found");

            d.Status = "Delivered";
            d.DeliveredAt = DateTime.Now;

            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
                order.Status = "Delivered";

            await _context.SaveChangesAsync();
            return true;
        }

        // ✅ Get all assigned orders for rider
        public async Task<IEnumerable<DeliveryDto>> GetAssignedOrdersAsync(int riderId)
        {
            var deliveries = await _context.Deliveries
                .Include(d => d.Order)
                    .ThenInclude(o => o.User)
                .Include(d => d.Rider)
                .Where(x => x.RiderId == riderId && x.Status == "Assigned")
                .ToListAsync();

            return deliveries.Select(d => new DeliveryDto
            {
                OrderId = d.OrderId,
                CustomerName = d.Order.User.FullName,
                RiderName = d.Rider.FullName,
                Address = d.Address,
                Status = d.Status,
                PickedUpAt = d.PickedUpAt
            });
        }

        // ✅ Get picked up orders
        public async Task<IEnumerable<DeliveryDto>> GetPickedUpOrdersAsync(int riderId)
        {
            var deliveries = await _context.Deliveries
                .Include(d => d.Order)
                    .ThenInclude(o => o.User)
                .Include(d => d.Rider)
                .Where(x => x.RiderId == riderId && x.Status == "PickedUp")
                .ToListAsync();

            return deliveries.Select(d => new DeliveryDto
            {
                OrderId = d.OrderId,
                CustomerName = d.Order.User.FullName,
                RiderName = d.Rider.FullName,
                Address = d.Address,
                Status = d.Status,
                PickedUpAt = d.PickedUpAt
            });
        }

        // ✅ Get on-the-way orders
        public async Task<IEnumerable<DeliveryDto>> GetOnTheWayOrdersAsync(int riderId)
        {
            var deliveries = await _context.Deliveries
                .Include(d => d.Order)
                    .ThenInclude(o => o.User)
                .Include(d => d.Rider)
                .Where(x => x.RiderId == riderId && x.Status == "OnTheWay")
                .ToListAsync();

            return deliveries.Select(d => new DeliveryDto
            {
                OrderId = d.OrderId,
                CustomerName = d.Order.User.FullName,
                RiderName = d.Rider.FullName,
                Address = d.Address,
                Status = d.Status,
                PickedUpAt = d.PickedUpAt
            });
        }
    }
}