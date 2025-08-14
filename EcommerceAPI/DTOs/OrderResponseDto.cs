namespace EcommerceAPI.DTOs
{
    public class OrderResponseDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty; // Include user email for convenience
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        // OLD: public string Status { get; set; } = string.Empty; // Removed
        public string OrderStatusName { get; set; } = string.Empty; // <--- NEW: Display name of the status
        public List<OrderItemResponseDto> OrderItems { get; set; } = new List<OrderItemResponseDto>();
    }

    public class OrderItemResponseDto
    {
        public int Id { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductImageUrl { get; set; } = string.Empty;

        public string ProductDescription { get; set; } = string.Empty; // Optional, but good for historical context
        public int Quantity { get; set; }
        public decimal Price { get; set; } // Price at the time of order
    }
}
