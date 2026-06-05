using System;
using System.Collections.Generic;

namespace EcommerceAPI.DTOs
{
    public class OrderDto
    {
        public int IdOrder { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public required string Status { get; set; }
        public int IdUser { get; set; }
        public List<OrderDetailDto> OrderDetails { get; set; } = new();
    }

    public class OrderDetailDto
    {
        public int IdDetail { get; set; }
        public int IdProduct { get; set; }
        public required string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }

    public class OrderCreateDto
    {
        public int IdUser { get; set; }
    }

    public class OrderStatusUpdateDto
    {
        public required string Status { get; set; }
    }
}
