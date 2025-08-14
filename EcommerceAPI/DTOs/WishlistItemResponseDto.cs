namespace EcommerceAPI.DTOs
{
    public class WishlistItemResponseDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; } // ID of the product in the wishlist
        public DateTime DateAdded { get; set; } // When the item was added to the wishlist
        // Optionally, you can include product details if needed
        public string ProductName { get; set; } = string.Empty;
        public string ProductImageUrl { get; set; } = string.Empty;
        public decimal ProductPrice { get; set; }
    }
}
