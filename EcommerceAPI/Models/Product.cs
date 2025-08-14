namespace EcommerceAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
        public string ImageUrl { get; set; } = string.Empty; // To store URL from Firebase Storage

        // Foreign key to Category
        public int CategoryId { get; set; }
        // Navigation property to Category
        public Category? Category { get; set; }
    }
}
