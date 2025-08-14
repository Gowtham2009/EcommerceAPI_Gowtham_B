using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTOs
{
    public class UpdateCartItemQuantityDto
    {
        [Required(ErrorMessage = "Cart Item ID is required.")]
        public int CartItemId { get; set; } // The ID of the ShoppingCartItem record

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }
    }
}
