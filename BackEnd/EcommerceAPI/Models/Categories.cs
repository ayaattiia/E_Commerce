namespace EcommerceAPI.Models
{
    public class Category
    {
        public int IdCategory { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public bool Active { get; set; } = true;

        public ICollection<Product>? Product { get; set; }
    }
}