namespace EcommerceAPI.Models
{
    public class Cart
    {
        public int IdCart { get; set; }

        public DateTime CreatedAt { get; set; }

        public int IdUser { get; set; }

        public User? User { get; set; }

        public ICollection<CartItem>? CartItems { get; set; }
    }
}