namespace EcommerceAPI.DTOs
{
    public class ProductDto
    {
        public int IdProduct { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? ImageUrl { get; set; }
        public bool Active { get; set; }
        public int IdCategory { get; set; }
        public string? CategoryName { get; set; }
    }

    public class ProductCreateDto
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? ImageUrl { get; set; }
        public int IdCategory { get; set; }
    }
}
