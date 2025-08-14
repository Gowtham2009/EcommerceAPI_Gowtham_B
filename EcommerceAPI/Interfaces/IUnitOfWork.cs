using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Interfaces
{
    public interface IUnitOfWork:IDisposable
    {
        IProductRepository Products { get; }
        ICategoryRepository Categories { get; }
        // Add other repositories here, e.g., IOrderRepository, IUserRepository
        IOrderRepository Orders { get; }

        DbContext DbContext { get; }

        Task<int> CompleteAsync(); // Save all changes across all repositories
    }
}
