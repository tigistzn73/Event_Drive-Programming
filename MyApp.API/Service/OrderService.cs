using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MyApp.API.DTOs;
using MyApp.API.Interfaces;
using MyApp.DATA.Context;
using MyApp.DATA.Entities;

namespace MyApp.API.Service
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public OrderService(
            AppDbContext context,
            IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // =====================================
        // CREATE ORDER
        // =====================================
        public async Task<OrderDto> CreateAsync(
            CreateOrderDto dto)
        {
            var order = new Order
            {
                UserId = dto.UserId,

                OrderTime = DateTime.Now,

                Status = "Pending",

                // IMPORTANT FIX
                OrderType = dto.OrderType,

                OrderItems = new List<OrderItem>()
            };

            decimal total = 0;

            foreach (var item in dto.Items)
            {
                var menu =
                    await _context.MenuItems
                    .FindAsync(item.MenuItemId);

                if (menu == null)
                    continue;

                var orderItem =
                    new OrderItem
                    {
                        MenuItemId =
                            item.MenuItemId,

                        Quantity =
                            item.Quantity,

                        Price =
                            menu.Price
                    };

                total +=
                    orderItem.Price *
                    orderItem.Quantity;

                order.OrderItems.Add(orderItem);
            }

            order.TotalAmount = total;

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            return await GetByIdAsync(order.Id);
        }

        // =====================================
        // UPDATE STATUS
        // =====================================
        public async Task<bool> UpdateStatusAsync(
            UpdateOrderStatusDto dto)
        {
            var order =
                await _context.Orders
                .FindAsync(dto.OrderId);

            if (order == null)
                return false;

            order.Status = dto.Status;

            if (dto.Status == "Preparing")
                order.StartedAt = DateTime.Now;

            if (dto.Status == "Ready")
                order.ReadyAt = DateTime.Now;

            if (dto.Status == "Delivered")
                order.DeliveredAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return true;
        }

        // =====================================
        // GET PENDING
        // =====================================
        public async Task<IEnumerable<OrderDto>>
            GetIncomingOrdersAsync()
        {
            return await GetByStatusAsync(
                "Pending");
        }

        // =====================================
        // GET PREPARING
        // =====================================
        public async Task<IEnumerable<OrderDto>>
            GetPreparingOrdersAsync()
        {
            return await GetByStatusAsync(
                "Preparing");
        }

        // =====================================
        // GET READY
        // =====================================
        public async Task<IEnumerable<OrderDto>>
            GetReadyOrdersAsync()
        {
            return await GetByStatusAsync(
                "Ready");
        }

        // =====================================
        // GET BY STATUS
        // =====================================
        public async Task<IEnumerable<OrderDto>>
            GetByStatusAsync(string status)
        {
            var orders =
                await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.MenuItem)
                .Where(o => o.Status == status)
                .ToListAsync();

            return orders.Select(order =>
                new OrderDto
                {
                    Id = order.Id,

                    CustomerName =
                        order.User != null
                        ? order.User.FullName
                        : "Unknown",

                    Status =
                        order.Status ?? "",

                    // IMPORTANT FIX
                    OrderType =
                        order.OrderType ?? "",

                    OrderTime =
                        order.OrderTime,

                    TotalAmount =
                        order.TotalAmount,

                    TotalItems =
                        order.OrderItems.Count,

                    Items = order.OrderItems
                        .Select(i =>
                            new OrderItemDto
                            {
                                ItemName =
                                    i.MenuItem != null
                                    ? i.MenuItem.Name
                                    : "",

                                Quantity =
                                    i.Quantity,

                                Price =
                                    i.Price
                            })
                        .ToList()
                });
        }

        // =====================================
        // GET BY ID
        // =====================================
        public async Task<OrderDto?> GetByIdAsync(
            int id)
        {
            var order =
                await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.MenuItem)
                .FirstOrDefaultAsync(
                    o => o.Id == id);

            if (order == null)
                return null;

            return new OrderDto
            {
                Id = order.Id,

                CustomerName =
                    order.User != null
                    ? order.User.FullName
                    : "Unknown",

                Status =
                    order.Status ?? "",

                // IMPORTANT FIX
                OrderType =
                    order.OrderType ?? "",

                OrderTime =
                    order.OrderTime,

                TotalAmount =
                    order.TotalAmount,

                TotalItems =
                    order.OrderItems.Count,

                Items =
                    order.OrderItems.Select(i =>
                        new OrderItemDto
                        {
                            ItemName =
                                i.MenuItem != null
                                ? i.MenuItem.Name
                                : "Unknown Item",

                            Quantity =
                                i.Quantity,

                            Price =
                                i.Price
                        }).ToList()
            };
        }

        // =====================================
        // GET ALL
        // =====================================
        public async Task<IEnumerable<OrderDto>>
            GetAllAsync()
        {
            var orders =
                await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.MenuItem)
                .ToListAsync();

            return orders.Select(order =>
                new OrderDto
                {
                    Id = order.Id,

                    CustomerName =
                        order.User != null
                        ? order.User.FullName
                        : "Unknown",

                    Status =
                        order.Status ?? "",

                    // IMPORTANT FIX
                    OrderType =
                        order.OrderType ?? "",

                    OrderTime =
                        order.OrderTime,

                    TotalAmount =
                        order.TotalAmount,

                    TotalItems =
                        order.OrderItems.Count,

                    Items =
                        order.OrderItems.Select(i =>
                            new OrderItemDto
                            {
                                ItemName =
                                    i.MenuItem != null
                                    ? i.MenuItem.Name
                                    : "Unknown Item",

                                Quantity =
                                    i.Quantity,

                                Price =
                                    i.Price
                            }).ToList()
                });
        }

        // =====================================
        // COMPLETED ORDERS
        // =====================================
        public async Task<IEnumerable<OrderDto>>
            GetCompletedOrdersAsync(
                DateTime date)
        {
            var orders =
                await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.MenuItem)
                .Where(o =>
                    o.Status == "Delivered" &&
                    o.OrderTime.Date == date.Date)
                .ToListAsync();

            return orders.Select(order =>
                new OrderDto
                {
                    Id = order.Id,

                    CustomerName =
                        order.User != null
                        ? order.User.FullName
                        : "Unknown",

                    Status =
                        order.Status ?? "",

                    // IMPORTANT FIX
                    OrderType =
                        order.OrderType ?? "",

                    OrderTime =
                        order.OrderTime,

                    TotalAmount =
                        order.TotalAmount,

                    TotalItems =
                        order.OrderItems.Count,

                    Items =
                        order.OrderItems.Select(i =>
                            new OrderItemDto
                            {
                                ItemName =
                                    i.MenuItem != null
                                    ? i.MenuItem.Name
                                    : "",

                                Quantity =
                                    i.Quantity,

                                Price =
                                    i.Price
                            })
                        .ToList()
                });
       
        
        }





     
    }
}
