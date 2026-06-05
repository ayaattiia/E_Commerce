namespace EcommerceAPI.Models
{
    public class Review
    {
        public int IdReview { get; set; }

        public int Rating { get; set; }

        public string? Comment { get; set; }

        public DateTime ReviewDate { get; set; }

        public int IdUser { get; set; }

        public User? User { get; set; }

        public int IdProduct { get; set; }

        public Product? Product { get; set; }
    }
}