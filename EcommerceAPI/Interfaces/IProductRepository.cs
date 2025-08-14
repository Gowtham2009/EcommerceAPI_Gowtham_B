using EcommerceAPI.Models;

namespace EcommerceAPI.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        void Update(Product product); // Update usually doesn't need async as it's tracked by EF
        void Delete(Product product); // Delete also usually doesn't need async
        // Add other specific methods as needed, e.g., GetProductsByCategory, SearchProducts
    }
}
