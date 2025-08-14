using EcommerceAPI.Data;
using EcommerceAPI.Interfaces;
using EcommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Repositories
{
    public class ShoppingCartRepository:IShoppingCartRepository
    {
        private readonly ApplicationDbContext _context;

        public ShoppingCartRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ShoppingCartItem> AddItemAsync(string userId, int productId, int quantity)
        {
            var existingItem = await _context.ShoppingCartItems.FirstOrDefaultAsync(sci => sci.UserId == userId && sci.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                _context.ShoppingCartItems.Update(existingItem);
                // The DateAdded field might not be updated here, if you want to track latest addition, update it.
            }
            else
            {
                var newItem = new ShoppingCartItem
                {
                    UserId = userId,
                    ProductId = productId,
                    Quantity = quantity,
                    DateAdded = System.DateTime.UtcNow // Set current time
                };
                await _context.ShoppingCartItems.AddAsync(newItem);
                existingItem = newItem; // Set existingItem to newItem for consistent return
            }

            await _context.SaveChangesAsync();
            return existingItem;
        }

        public async Task<ShoppingCartItem> UpdateItemQuantityAsync(int cartItemId, int quantity)
        {
            var item = await _context.ShoppingCartItems.FindAsync(cartItemId);
            if (item == null)
            {
                return null;
            }

            item.Quantity = quantity;
            _context.ShoppingCartItems.Update(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task RemoveItemAsync(int cartItemId)
        {
            var item = await _context.ShoppingCartItems.FindAsync(cartItemId);
            if (item != null)
            {
                _context.ShoppingCartItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task ClearCartAsync(string userId)
        {
            var cartItems = await _context.ShoppingCartItems
                .Where(sci => sci.UserId == userId)
                .ToListAsync();
            _context.ShoppingCartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();
        }

        public async Task<List<ShoppingCartItem>> GetCartItemsByUserIdAsync(string userId)
        {
            return await _context.ShoppingCartItems
                .Where(sci => sci.UserId == userId)
                .Include(sci => sci.Product) // Eager load product details for DTO mapping
                .ToListAsync();
        }

        public async Task<ShoppingCartItem> GetCartItemByIdAsync(int cartItemId)
        {
            return await _context.ShoppingCartItems
                .Include(sci => sci.Product)
                .FirstOrDefaultAsync(sci => sci.Id == cartItemId);
        }

    }
}
