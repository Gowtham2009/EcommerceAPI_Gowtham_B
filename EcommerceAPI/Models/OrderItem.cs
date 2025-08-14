using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceAPI.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; } // Navigation property

        public int? ProductId { get; set; }
        public Product? Product { get; set; } // Navigation property

        // Denormalized product details at the time of order:
        [Required]
        [MaxLength(255)]
        public string ProductName { get; set; } = string.Empty;

        public string ProductDescription { get; set; } = string.Empty; // Optional, but good for historical context

        [MaxLength(2048)] // URL max length
        public string ProductImageUrl { get; set; } = string.Empty;
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; } // Price of product at the time of order
    }
}
