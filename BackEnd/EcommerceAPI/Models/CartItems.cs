//using EcommerceAPI.Models;


namespace EcommerceAPI.Models
{
    public class CartItem
    {
        public int IdCartItem { get; set; }

        public int Quantity { get; set; }

        public int IdCart { get; set; }

        public Cart? Cart { get; set; }

        public int IdProduct { get; set; }

        public Product? Product { get; set; }
    }
}