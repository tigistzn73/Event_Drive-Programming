using Microsoft.EntityFrameworkCore;
using MyApp.API.DTOs;
using MyApp.API.Interfaces;
using MyApp.DATA.Context;
using MyApp.DATA.Entities;

namespace MyApp.API.Service
{
    public class CartService : ICartService
    {
        private readonly AppDbContext _context;

        public CartService(AppDbContext context)
        {
            _context = context;
        }

        // ===============================
        // ADD TO CART
        // ===============================
        public async Task<bool> AddToCartAsync(AddToCartDto dto)
        {
            // =====================================
            // CHECK USER
            // =====================================
            var userExists = await _context.Users
                .AnyAsync(x => x.Id == dto.UserId);

            if (!userExists)
                return false;

            // =====================================
            // CHECK MENU ITEM
            // =====================================
            var menuItem = await _context.MenuItems
                .FindAsync(dto.MenuItemId);

            if (menuItem == null)
                return false;

            // =====================================
            // GET CART
            // =====================================
            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c =>
                    c.UserId == dto.UserId);

            // =====================================
            // CREATE CART
            // =====================================
            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = dto.UserId,
                    Items = new List<CartItem>()
                };

                _context.Carts.Add(cart);

                await _context.SaveChangesAsync();
            }

            // =====================================
            // CHECK EXISTING ITEM
            // =====================================
            var existingItem = cart.Items
                .FirstOrDefault(x =>
                    x.MenuItemId == dto.MenuItemId);

            // =====================================
            // IF ITEM EXISTS
            // UPDATE QUANTITY ONLY
            // =====================================
            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;

                _context.CartItems.Update(existingItem);
            }
            else
            {
                // =================================
                // ADD NEW ITEM
                // =================================
                CartItem item = new CartItem
                {
                    CartId = cart.Id,
                    MenuItemId = dto.MenuItemId,
                    Quantity = dto.Quantity
                };

                _context.CartItems.Add(item);
            }

            // =====================================
            // SAVE
            // =====================================
            await _context.SaveChangesAsync();

            return true;
        }
        // ===============================
        // GET CART
        // ===============================
        public async Task<CartDto> GetCartAsync(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.MenuItem)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                return new CartDto
                {
                    UserId = userId,
                    Items = new List<CartItemDto>(),
                    SubTotal = 0,
                    Tax = 0,
                    Total = 0
                };
            }

            var dto = new CartDto
            {
                UserId = userId,
                Items = new List<CartItemDto>()
            };

            decimal subtotal = 0;

            foreach (var item in cart.Items)
            {
                if (item.MenuItem == null)
                    continue;

                decimal total = item.Quantity * item.MenuItem.Price;

                dto.Items.Add(new CartItemDto
                {
                    MenuItemId = item.MenuItemId,
                    ItemName = item.MenuItem.Name,
                    Price = item.MenuItem.Price,
                    Quantity = item.Quantity,
                    Total = total,

                    // ✅ IMAGE SUPPORT
                    ImageUrl = item.MenuItem.ImageUrl
                });

                subtotal += total;
            }

            dto.SubTotal = subtotal;
            dto.Tax = subtotal * 0.05m;
            dto.Total = dto.SubTotal + dto.Tax;

            return dto;
        }

        // ===============================
        // REMOVE ITEM
        // ===============================
        public async Task<bool> RemoveFromCartAsync(
            int userId,
            int menuItemId)
        {
            try
            {
                // ===============================
                // FIND CART ITEM
                // ===============================
                var item = await _context.CartItems
                    .FirstOrDefaultAsync(x =>
                        x.MenuItemId == menuItemId &&
                        x.Cart.UserId == userId);

                // ===============================
                // CHECK NULL
                // ===============================
                if (item == null)
                    return false;

                // ===============================
                // REMOVE
                // ===============================
                _context.CartItems.Remove(item);

                // ===============================
                // SAVE
                // ===============================
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return false;
            }
        }

        // ===============================
        // CLEAR CART
        // ===============================
        public async Task<bool> ClearCartAsync(int userId)
        {
            var items = await _context.CartItems
                .Include(x => x.Cart)
                .Where(x => x.Cart.UserId == userId)
                .ToListAsync();

            _context.CartItems.RemoveRange(items);

            await _context.SaveChangesAsync();

            return true;
        }

        // ===============================
        // UPDATE QUANTITY
        // ===============================
        public async Task<bool> UpdateQuantityAsync(
            int userId,
            int menuItemId,
            int quantity)
        {
            var item = await _context.CartItems
                .Include(x => x.Cart)
                .FirstOrDefaultAsync(x =>
                    x.Cart.UserId == userId &&
                    x.MenuItemId == menuItemId);

            if (item == null)
                return false;

            item.Quantity = quantity;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}