using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.Models
{
    public class ShoppingCartItem
    {
        [Key]
        public int Id { get; set; }

        // Foreign Key to the User (ApplicationUser)
        [Required]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; } // Navigation property

        // Foreign Key to the Product
        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; } // Navigation property

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        // When the item was added/last updated (useful for cleanup or analytics)
        public DateTime DateAdded { get; set; } = DateTime.UtcNow;
    }
}
