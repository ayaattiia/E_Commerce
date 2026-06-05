using System;
using System.Collections.Generic;

namespace EcommerceAPI.DTOs
{
    public class CartDto
    {
        public int IdCart { get; set; }
        public int IdUser { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<CartItemDto> CartItems { get; set; } = new();
    }

    public class CartItemDto
    {
        public int IdCartItem { get; set; }
        public int IdProduct { get; set; }
        public required string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string? ProductImageUrl { get; set; }
        public int Quantity { get; set; }
    }

    public class CartItemCreateDto
    {
        public int IdUser { get; set; }
        public int IdProduct { get; set; }
        public int Quantity { get; set; }
    }

    public class CartItemUpdateDto
    {
        public int Quantity { get; set; }
    }
}
