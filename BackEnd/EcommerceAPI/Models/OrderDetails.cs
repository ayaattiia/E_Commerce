namespace EcommerceAPI.Models
{
    public class OrderDetail
    {
        public int IdDetail { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public int IdOrder { get; set; }

        public Order? Order { get; set; }

        public int IdProduct { get; set; }

        public Product? Product { get; set; }
    }
}