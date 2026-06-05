namespace EcommerceAPI.DTOs
{
    public class CategoryDto
    {
        public int IdCategory { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public bool Active { get; set; }
    }

    public class CategoryCreateDto
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
    }
}
