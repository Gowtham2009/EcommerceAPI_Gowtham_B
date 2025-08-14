using System.Security.Claims;
using EcommerceAPI.Data;
using EcommerceAPI.DTOs;
using EcommerceAPI.Interfaces;
using EcommerceAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager; // Used to get current user ID
        private readonly ApplicationDbContext _dbContext;

        public OrdersController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager, ApplicationDbContext dbContext)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _dbContext = dbContext;
        }

        // Helper method to get the current user's ID
        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // GET: api/Orders (Admin only to view all orders)
        [HttpGet]
        [Authorize(Roles = "Admin")] // Only Admins can view all orders
        public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetAllOrders()
        {
            var orders = await _unitOfWork.Orders.GetAllOrdersWithDetailsAsync();

            var orderDtos = orders.Select(o => new OrderResponseDto
            {
                Id = o.Id,
                UserId = o.UserId,
                UserEmail = o.User?.Email ?? "N/A", // Null check for User
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                OrderStatusName = o.OrderStatus?.Name ?? "Unknown", // <--- Use the Status Name
                OrderItems = o.OrderItems.Select(oi => new OrderItemResponseDto
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.ProductName, // Null check for Product
                    ProductImageUrl = oi.ProductImageUrl,
                    Quantity = oi.Quantity,
                    Price = oi.Price
                }).ToList()
            }).ToList();

            return Ok(orderDtos);
        }

        // GET: api/Orders/MyOrders (Get orders for the currently authenticated user)
        [HttpGet("MyOrders")]
        [Authorize(Roles = "Customer,Admin")] // Both Customers and Admins can view their own orders
        public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetMyOrders()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            // Ensure GetUserOrdersAsync eager loads OrderStatus and Product details
            var orders = await _unitOfWork.Orders.GetUserOrdersAsync(userId);

            var orderDtos = orders.Select(o => new OrderResponseDto
            {
                Id = o.Id,
                UserId = o.UserId,
                UserEmail = o.User?.Email ?? "N/A",
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                OrderStatusName = o.OrderStatus?.Name ?? "Unknown", // <--- Use the Status Name
                OrderItems = o.OrderItems.Select(oi => new OrderItemResponseDto
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.ProductName,
                    ProductImageUrl = oi.ProductImageUrl,
                    ProductDescription = oi.ProductDescription,
                    Quantity = oi.Quantity,
                    Price = oi.Price
                }).ToList()
            }).ToList();

            return Ok(orderDtos);
        }

        // GET: api/Orders/5 (Get a specific order by ID, restricted to owner or admin)
        [HttpGet("{id}")]
        [Authorize(Roles = "Customer,Admin")]
        public async Task<ActionResult<OrderResponseDto>> GetOrderById(int id)
        {
            var userId = GetCurrentUserId();
            var isAdmin = User.IsInRole("Admin");

            var order = await _unitOfWork.Orders.GetOrderByIdWithDetailsAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            // Ensure user can only view their own orders unless they 
            if (order.UserId != userId && !isAdmin) return Forbid();
            // Allow access if user is admin OR if user is the owner of the order
            var orderDto = new OrderResponseDto
            {
                Id = order.Id,
                UserId = order.UserId,
                UserEmail = order.User?.Email ?? "N/A", // From eager loaded User
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                OrderStatusName = order.OrderStatus?.Name ?? "Unknown", // <--- Use the Status Name
                OrderItems = order.OrderItems.Select(oi => new OrderItemResponseDto
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.ProductName,
                    ProductImageUrl = oi.ProductImageUrl,
                    Quantity = oi.Quantity,
                    Price = oi.Price
                }).ToList()
            };

            return Ok(orderDto);
        }


        // POST: api/Orders (Create a new order)
        [HttpPost]
        [Authorize(Roles = "Customer,Admin")]
        public async Task<ActionResult<OrderResponseDto>> CreateOrder([FromBody] CreateOrderDto createOrderDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            // Get the execution strategy from the DbContext
            var strategy = _unitOfWork.DbContext.Database.CreateExecutionStrategy();

            Order newOrder = null; // Declare newOrder outside the lambda

            await strategy.ExecuteAsync(async () => // <--- WRAP THE ENTIRE TRANSACTION LOGIC HERE
            {
                using var transaction = await _unitOfWork.DbContext.Database.BeginTransactionAsync();
                try
                {
                    // Find the 'Pending' status ID
                    var pendingStatus = await _dbContext.OrderStatuses.FirstOrDefaultAsync(os => os.Name == "Pending");
                    if (pendingStatus == null)
                    {
                        throw new InvalidOperationException("Default 'Pending' order status not found. Please seed order statuses.");
                    }

                    newOrder = new Order // Initialize newOrder inside the lambda
                    {
                        UserId = userId,
                        OrderDate = DateTime.UtcNow,
                        OrderStatusId = pendingStatus.Id, // Initial status
                        OrderItems = new List<OrderItem>()
                    };

                    decimal totalAmount = 0;

                    foreach (var itemDto in createOrderDto.Items)
                    {
                        // Ensure product includes category if needed for DTO transformation later
                        // In Products.GetByIdAsync, you might want to Include(p => p.Category)
                        var product = await _unitOfWork.Products.GetByIdAsync(itemDto.ProductId);
                        // --- MODIFIED LOGIC HERE ---
                        // Check for null first and handle it
                        if (product == null)
                        {
                            await transaction.RollbackAsync();
                            throw new Exception($"Product with ID {itemDto.ProductId} not found.");
                        }

                        // Now that we know 'product' is NOT null, we can safely check QuantityInStock
                        if (product.QuantityInStock < itemDto.Quantity)
                        {
                            await transaction.RollbackAsync();
                            throw new Exception($"Insufficient stock for product '{product.Name}'. Available: {product.QuantityInStock}, Requested: {itemDto.Quantity}");
                        }

                        // Decrease stock
                        product.QuantityInStock -= itemDto.Quantity;
                        _unitOfWork.Products.Update(product); // Mark for update

                        // Create OrderItem and DENORMALIZE product details
                        var orderItem = new OrderItem
                        {
                            ProductId = product.Id,
                            ProductName = product.Name,           // <--- Copy Name
                            ProductDescription = product.Description, // <--- Copy Description
                            ProductImageUrl = product.ImageUrl,   // <--- Copy Image URL
                            Quantity = itemDto.Quantity,
                            Price = product.Price
                        };
                        newOrder.OrderItems.Add(orderItem);

                        totalAmount += (itemDto.Quantity * product.Price);
                    }

                    newOrder.TotalAmount = totalAmount;

                    await _unitOfWork.Orders.AddAsync(newOrder); // Add the new order
                    await _unitOfWork.CompleteAsync(); // Save all changes within the transaction

                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    // Rollback is usually done by the strategy itself if it retries.
                    // If you catch and rethrow, the strategy might still handle it.
                    // For explicit error handling before rethrowing, ensure rollback.
                    await transaction.RollbackAsync();
                    throw; // Rethrow the original exception to be caught outside the strategy
                }
            });

            // Now, after the transaction (which is wrapped by the strategy) completes:
            // Fetch the created order with its relations for the DTO
            // This might require a separate method in your OrderRepository to eager load User and OrderItems, Products within OrderItems
            var createdOrder = await _unitOfWork.Orders.GetOrderByIdWithDetailsAsync(newOrder.Id); // You'll need to add this method to IOrderRepository/OrderRepository

            if (createdOrder == null)
            {
                // This shouldn't happen if the transaction committed, but as a safeguard
                return StatusCode(500, "Order was created but could not be retrieved for response.");
            }

            var createdOrderDto = new OrderResponseDto
            {
                Id = createdOrder.Id,
                UserId = createdOrder.UserId,
                UserEmail = (await _userManager.FindByIdAsync(createdOrder.UserId))?.Email ?? "N/A",
                OrderDate = createdOrder.OrderDate,
                TotalAmount = createdOrder.TotalAmount,
                OrderStatusName = createdOrder.OrderStatus?.Name ?? "Unknown", // <--- NEW: Get name from navigation property
                OrderItems = createdOrder.OrderItems.Select(oi => new OrderItemResponseDto
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.ProductName, // This relies on eager loading Product in GetOrderByIdWithDetailsAsync
                    ProductImageUrl = oi.ProductImageUrl,
                    Quantity = oi.Quantity,
                    Price = oi.Price
                }).ToList()
            };

            return CreatedAtAction(nameof(GetOrderById), new { id = createdOrderDto.Id }, createdOrderDto);
        }
        // Modify your GetOrderById and GetUserOrdersAsync to eager load OrderStatus
        // IOrderRepository should have methods that Include OrderStatus as well.
        // Example for GetOrderByIdWithDetailsAsync from IOrderRepository:
        // This method in OrderRepository needs to Include(o => o.OrderStatus)
        // And also Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
        // and Include(o => o.User)


        // PUT: api/Orders/5/status (Update order status - Admin only)
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")] // Only Admins can update order status
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] string newStatusName)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id); // Or GetOrderByIdWithDetailsAsync if you need other details
            if (order == null) return NotFound();

            var newStatus = await _dbContext.OrderStatuses.FirstOrDefaultAsync(os => os.Name == newStatusName);
            if (newStatus == null)
            {
                return BadRequest("Invalid status name provided.");
            }

            order.OrderStatusId = newStatus.Id;
            _unitOfWork.Orders.Update(order);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // DELETE: api/Orders/5 (Admin only to delete an order)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // Only Admins can delete orders
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            // IMPORTANT: If you want to put stock back, do it here before deleting order items
            // foreach (var item in order.OrderItems)
            // {
            //     var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            //     if (product != null)
            //     {
            //         product.QuantityInStock += item.Quantity;
            //         _unitOfWork.Products.Update(product);
            //     }
            // }

            _unitOfWork.Orders.Delete(order); // This will also delete OrderItems due to cascade delete
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
    }
}
