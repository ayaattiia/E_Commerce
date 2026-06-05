namespace EcommerceAPI.Models
{
    public class User
    {
        public int IdUser { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public string Role { get; set; } = "Customer";

        public bool Active { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        public ICollection<Order>? Orders { get; set; }

        public ICollection<Review>? Reviews { get; set; }

        public ICollection<Cart>? Cart { get; set; }
    }
}