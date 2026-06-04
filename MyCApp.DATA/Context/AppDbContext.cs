using Microsoft.EntityFrameworkCore;
using MyApp.DATA.Entities;

namespace MyApp.DATA.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<Delivery> Deliveries { get; set; }
        public DbSet<Payment> Payments { get; set; }

        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // OrderItem رابطه
            modelBuilder.Entity<OrderItem>()
                .HasOne(o => o.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(o => o.OrderId);

            modelBuilder.Entity<OrderItem>()
                .HasOne(o => o.MenuItem)
                .WithMany(m => m.OrderItems)
                .HasForeignKey(o => o.MenuItemId);

            // Delivery relation
            modelBuilder.Entity<Delivery>()
        .HasOne(d => d.Order)
        .WithOne(o => o.Delivery)
        .HasForeignKey<Delivery>(d => d.OrderId)
        .OnDelete(DeleteBehavior.Restrict); // 🔥 FIX

            modelBuilder.Entity<Delivery>()
                .HasOne(d => d.Rider)
                .WithMany()
                .HasForeignKey(d => d.RiderId)
                .OnDelete(DeleteBehavior.Restrict); // 🔥 FIX

            // Payment relation
            modelBuilder.Entity<Payment>()
      .HasOne(p => p.Order)
      .WithOne(o => o.Payment)
      .HasForeignKey<Payment>(p => p.OrderId)
      .OnDelete(DeleteBehavior.Restrict);

            // Cart relation
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.Items)
                .HasForeignKey(ci => ci.CartId);
        }
    }
}