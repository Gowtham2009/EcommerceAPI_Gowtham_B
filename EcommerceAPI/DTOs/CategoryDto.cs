namespace EcommerceAPI.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        // DO NOT include ICollection<Product> Products here if you want to break the cycle when getting categories.
        // If you need products WITH a category, create a separate DTO like CategoryWithProductsDto.
    }
}
