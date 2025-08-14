using EcommerceAPI.Models;

namespace EcommerceAPI.Interfaces
{
    public interface IShoppingCartRepository
    {
        Task<ShoppingCartItem> AddItemAsync(string userId, int productId, int quantity);
        Task<ShoppingCartItem> UpdateItemQuantityAsync(int cartItemId, int quantity);
        Task RemoveItemAsync(int cartItemId);
        Task ClearCartAsync(string userId);
        Task<List<ShoppingCartItem>> GetCartItemsByUserIdAsync(string userId);
        Task<ShoppingCartItem> GetCartItemByIdAsync(int cartItemId);
    }
}
