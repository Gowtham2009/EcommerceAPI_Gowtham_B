using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.Models
{
    public class OrderStatus
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty; // e.g., "Pending", "Shipped", "Delivered"

        [MaxLength(255)]
        public string Description { get; set; } = string.Empty; // Optional: more details about the status

        // Navigation property for Orders (one status can apply to many orders)
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
