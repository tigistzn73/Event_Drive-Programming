
using System;
using System.Collections.Generic;

namespace MyApp.API.DTOs
{
    // =====================================
    // CREATE ORDER DTO
    // =====================================
    public class CreateOrderDto
    {
        public int UserId { get; set; }

        // Delivery / Takeaway
        public string OrderType { get; set; } = "";

        public List<CreateOrderItemDto> Items
        { get; set; } = new();
    }

    // =====================================
    // CREATE ORDER ITEM DTO
    // =====================================
    public class CreateOrderItemDto
    {
        public int MenuItemId { get; set; }

        public int Quantity { get; set; }
    }

    // =====================================
    // ORDER DTO
    // =====================================
    public class OrderDto
    {
        public int Id { get; set; }

        public string CustomerName
        { get; set; } = "";

        public string Status
        { get; set; } = "";

        public DateTime OrderTime
        { get; set; }

        public DateTime? StartedAt
        { get; set; }

        public DateTime? ReadyAt
        { get; set; }

        public decimal TotalAmount
        { get; set; }

        // IMPORTANT FIX
        public List<OrderItemDto> Items
        { get; set; } = new();
        public int TotalItems { get; set; }
        public DateTime OrderDate { get; set; }

        public string OrderType { get; set; }
        public string Phone { get; set; }

        public string Address { get; set; }

        public string PaymentMethod { get; set; }

    }
    // =====================================
    // ORDER ITEM DTO
    // =====================================
    public class OrderItemDto
    {
        public string ItemName
        { get; set; } = "";

        public int Quantity
        { get; set; }

        public decimal Price
        { get; set; }
    }

    // =====================================
    // UPDATE STATUS DTO
    // =====================================
    public class UpdateOrderStatusDto
    {
        public int OrderId { get; set; }

        public string Status
        { get; set; } = "";
    }
}

