namespace EcommerceAPI.DTOs
{
    public class ShoppingCartResponseDto
    {
        public string UserId { get; set; }
        public List<ShoppingCartItemResponseDto> Items { get; set; } = new List<ShoppingCartItemResponseDto>();
        public int TotalItems => Items.Sum(item => item.Quantity);
        public decimal CartTotal => Items.Sum(item => item.Subtotal);
    }
}
