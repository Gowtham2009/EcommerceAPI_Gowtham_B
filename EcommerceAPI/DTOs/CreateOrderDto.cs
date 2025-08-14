using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTOs
{
    public class CreateOrderDto
    {

        [Required]
        [MinLength(1, ErrorMessage = "An order must have at least one item.")]
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();

        // You might add shipping address, payment method etc. here
        // public string ShippingAddress { get; set; } = string.Empty;
        // public string PaymentMethod { get; set; } = string.Empty;
    }
}
