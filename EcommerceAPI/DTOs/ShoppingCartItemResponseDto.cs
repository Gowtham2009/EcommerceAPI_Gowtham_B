namespace EcommerceAPI.DTOs
{
    public class ShoppingCartItemResponseDto
    {
        public int Id { get; set; } // The ID of the ShoppingCartItem record
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImageUrl { get; set; }
        public decimal Price { get; set; } // Current price of the product
        public int Quantity { get; set; }
        public decimal Subtotal => Price * Quantity; // Calculated subtotal for this item
    }
}
