using MyApp.DATA.Entities;

namespace MyApp.API.DTOs
{
    public class AddToCartDto
    {
        public int UserId { get; set; }

        public int MenuItemId { get; set; }

        // =========================
        // OPTIONAL
        // =========================
        public string? ItemName { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public string? ImageUrl { get; set; }
    }

    public class CartDto
    {
        public int UserId { get; set; }

        public List<CartItemDto> Items { get; set; }

        public decimal SubTotal { get; set; }

        public decimal Tax { get; set; }

        public decimal Total { get; set; }
    }

    public class CartItemDto
    {
        public int MenuItemId { get; set; }

        public string? ItemName { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public decimal Total { get; set; }

        public MenuItem? MenuItem { get; set; }

        public string? ImageUrl { get; set; }
    }
}