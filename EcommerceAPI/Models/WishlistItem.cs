using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.Models
{
    public class WishlistItem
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

        // When the item was added to the wishlist
        public DateTime DateAdded { get; set; } = DateTime.UtcNow;
    }
}
