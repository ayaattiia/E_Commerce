namespace EcommerceAPI.Models
{
    public class Order
    {
        public int IdOrder { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; }

        public string Status { get; set; } = "Pending";

        public int IdUser { get; set; }

        public User? User { get; set; }

        public ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}