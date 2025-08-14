using EcommerceAPI.Models;

namespace EcommerceAPI.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllOrdersWithDetailsAsync();
        Task<Order?> GetByIdAsync(int id);

        Task<Order?> GetOrderByIdWithDetailsAsync(int orderId);
        Task AddAsync(Order order);
        void Update(Order order);
        void Delete(Order order);
        Task<IEnumerable<Order>> GetUserOrdersAsync(string userId); // To fetch user-specific orders
    }
}
