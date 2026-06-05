namespace EcommerceAPI.Models
{
    public class Product
    {
        public int IdProduct { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public string? ImageUrl { get; set; }

        public bool Active { get; set; } = true;

        public int IdCategory { get; set; }

        public Category? Category { get; set; }

        public ICollection<CartItem>? CartItems { get; set; }

        public ICollection<OrderDetail>? OrderDetails { get; set; }

        public ICollection<Review>? Reviews { get; set; }
    }
}