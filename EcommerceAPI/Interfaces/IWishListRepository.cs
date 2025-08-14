using EcommerceAPI.Models;

namespace EcommerceAPI.Interfaces
{
    public interface IWishListRepository
    {
        Task<WishlistItem?> GetWishlistItemByIdAsync(int wishlistItemId);
        Task<List<WishlistItem>> GetUserWishlistAsync(string userId);
        Task<WishlistItem> AddWishlistItemAsync(WishlistItem wishlistItem);
        Task RemoveWishlistItemAsync(WishlistItem wishlistItem);
        Task<WishlistItem?> GetWishlistItemByProductAndUserAsync(string userId, int productId);
    }
}
