using System;

namespace EcommerceAPI.DTOs
{
    public class ReviewDto
    {
        public int IdReview { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime ReviewDate { get; set; }
        public int IdUser { get; set; }
        public string? UserFullName { get; set; }
        public int IdProduct { get; set; }
        public string? ProductName { get; set; }
    }

    public class ReviewCreateDto
    {
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public int IdUser { get; set; }
        public int IdProduct { get; set; }
    }
}
