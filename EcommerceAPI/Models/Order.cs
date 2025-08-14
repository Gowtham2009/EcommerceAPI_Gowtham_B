using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceAPI.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string? UserId { get; set; } // Matches IdentityUser.Id type (string)
        public ApplicationUser? User { get; set; } // Navigation property

        public DateTime OrderDate { get; set; } = DateTime.UtcNow; // Set default to current UTC time

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        // OLD: public string Status { get; set; } = string.Empty; // Removed

        // NEW: Foreign key to OrderStatus table
        public int OrderStatusId { get; set; }
        public OrderStatus OrderStatus { get; set; } = null!; // Navigation property

        // Navigation property for order items
        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}
