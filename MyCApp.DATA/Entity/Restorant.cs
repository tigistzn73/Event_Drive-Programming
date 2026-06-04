namespace MyApp.DATA.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }

        public string Role { get; set; } // Admin, Kitchen, Delivery, Cashier
        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation
        public ICollection<Order> Orders { get; set; }
    }
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<MenuItem> MenuItems { get; set; }
    }
    public class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }

        public bool IsAvailable { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
    
    
 }


    public class Order
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public DateTime OrderTime { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? ReadyAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

        public string Status { get; set; }
        // Pending, Preparing, Ready, OutForDelivery, Delivered, Cancelled

        public string OrderType { get; set; } // DineIn, Takeaway, Delivery

        public decimal TotalAmount { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
        public Delivery Delivery { get; set; }
        public Payment Payment { get; set; }
    }
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; }

        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public decimal Total => Quantity * Price;
    }

    public class Delivery
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int RiderId { get; set; } // Delivery Staff
        public User Rider { get; set; }

        public string Address { get; set; }

        public DateTime? PickedUpAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

        public string Status { get; set; }
        // Assigned, PickedUp, OnTheWay, Delivered
    }
    public class Payment
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public decimal Amount { get; set; }
        public string Method { get; set; } // Cash, Card, Mobile
        public string Status { get; set; } // Pending, Success, Failed

        public DateTime PaymentDate { get; set; }
    }

    public class Cart
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public ICollection<CartItem> Items { get; set; }
    }
    public class CartItem
    {
        public int Id { get; set; }

        public int CartId { get; set; }
        public Cart Cart { get; set; }

        public int MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; }

        public int Quantity { get; set; }
    }
}