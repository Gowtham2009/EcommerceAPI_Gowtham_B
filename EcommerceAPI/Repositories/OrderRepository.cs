using EcommerceAPI.Data;
using EcommerceAPI.Interfaces;
using EcommerceAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EcommerceAPI.Repositories
{
    // Ensure the GenericRepository<T> class is defined and accessible.  
    // If it is part of your project, verify its namespace and add the correct using directive.  
    // If it is missing, you need to implement it or include the library that provides it.  

    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _context.Orders
                                 .Include(o => o.User)
                                 .Include(o => o.OrderItems)
                                     .ThenInclude(oi => oi.Product)
                                 .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders
                                 .Include(o => o.User)
                                 .Include(o => o.OrderItems)
                                     .ThenInclude(oi => oi.Product)
                                 .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
        }

        public void Update(Order order)
        {
            _context.Orders.Update(order);
        }

        public void Delete(Order order)
        {
            _context.Orders.Remove(order);
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(string userId)
        {
            return await _context.Orders
                                 .Where(o => o.UserId == userId)
                                 .Include(o => o.OrderItems)
                                     .ThenInclude(oi => oi.Product)
                                 .OrderByDescending(o => o.OrderDate)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(string userId)
        {
            return await _context.Orders
                                 .Where(o => o.UserId == userId)
                                 .Include(o => o.OrderItems)
                                     .ThenInclude(oi => oi.Product) // Still good to include if Product is not null
                                 .Include(o => o.OrderStatus) // <--- Eager load OrderStatus
                                 .Include(o => o.User) // <--- Eager load User for email
                                 .OrderByDescending(o => o.OrderDate)
                                 .ToListAsync();
        }

        public async Task<Order?> GetOrderByIdWithDetailsAsync(int orderId)
        {
            return await _context.Orders
                                 .Include(o => o.OrderItems)
                                     .ThenInclude(oi => oi.Product)
                                 .Include(o => o.User)
                                 .Include(o => o.OrderStatus) // <--- Eager load OrderStatus
                                 .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task<IEnumerable<Order>> GetAllOrdersWithDetailsAsync() // <--- New method
        {
            return await _context.Orders
                                 .Include(o => o.OrderItems)
                                     .ThenInclude(oi => oi.Product)
                                 .Include(o => o.User)
                                 .Include(o => o.OrderStatus) // <--- Eager load OrderStatus
                                 .OrderByDescending(o => o.OrderDate)
                                 .ToListAsync();
        }
    }
}
