using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTOs
{
    public class AddWishlistItemDto
    {
        [Required]
        public int ProductId { get; set; }
    }
}
