using EcommerceAPI.Data;
using EcommerceAPI.Interfaces;
using EcommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Repositories
{
    public class WishlistRepository : IWishListRepository
    {
        private readonly ApplicationDbContext _context;
        public WishlistRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<WishlistItem?> GetWishlistItemByIdAsync(int wishlistItemId)
        {
            return await _context.WishlistItems
                                 .Include(wi => wi.Product) // Eager load product details
                                 .FirstOrDefaultAsync(wi => wi.Id == wishlistItemId);
        }

        public async Task<List<WishlistItem>> GetUserWishlistAsync(string userId)
        {
            return await _context.WishlistItems
                                 .Where(wi => wi.UserId == userId)
                                 .Include(wi => wi.Product) // Eager load product details
                                 .OrderBy(wi => wi.DateAdded)
                                 .ToListAsync();
        }

        public async Task<WishlistItem> AddWishlistItemAsync(WishlistItem wishlistItem)
        {
            _context.WishlistItems.Add(wishlistItem);
            await _context.SaveChangesAsync();
            return wishlistItem;
        }

        public async Task RemoveWishlistItemAsync(WishlistItem wishlistItem)
        {
            _context.WishlistItems.Remove(wishlistItem);
            await _context.SaveChangesAsync();
        }

        public async Task<WishlistItem?> GetWishlistItemByProductAndUserAsync(string userId, int productId)
        {
            return await _context.WishlistItems
                                 .FirstOrDefaultAsync(wi => wi.UserId == userId && wi.ProductId == productId);
        }
    }
}
