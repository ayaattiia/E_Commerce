using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Select(o => new OrderDto
                {
                    IdOrder = o.IdOrder,
                    TotalAmount = o.TotalAmount,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    IdUser = o.IdUser,
                    OrderDetails = o.OrderDetails != null
                        ? o.OrderDetails.Select(od => new OrderDetailDto
                          {
                              IdDetail = od.IdDetail,
                              IdProduct = od.IdProduct,
                              ProductName = od.Product != null ? od.Product.Name : "Produit Inconnu",
                              UnitPrice = od.UnitPrice,
                              Quantity = od.Quantity
                          }).ToList()
                        : new List<OrderDetailDto>()
                })
                .ToListAsync();

            return Ok(orders);
        }

        // GET: api/orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.IdOrder == id);

            if (order == null)
            {
                return NotFound("Commande non trouvée.");
            }

            var dto = new OrderDto
            {
                IdOrder = order.IdOrder,
                TotalAmount = order.TotalAmount,
                OrderDate = order.OrderDate,
                Status = order.Status,
                IdUser = order.IdUser,
                OrderDetails = order.OrderDetails != null
                    ? order.OrderDetails.Select(od => new OrderDetailDto
                      {
                          IdDetail = od.IdDetail,
                          IdProduct = od.IdProduct,
                          ProductName = od.Product != null ? od.Product.Name : "Produit Inconnu",
                          UnitPrice = od.UnitPrice,
                          Quantity = od.Quantity
                      }).ToList()
                    : new List<OrderDetailDto>()
            };

            return Ok(dto);
        }

        // GET: api/orders/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetUserOrders(int userId)
        {
            var userExists = await _context.Users.AnyAsync(u => u.IdUser == userId && u.Active);
            if (!userExists)
            {
                return NotFound("Utilisateur non trouvé.");
            }

            var orders = await _context.Orders
                .Where(o => o.IdUser == userId)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Select(o => new OrderDto
                {
                    IdOrder = o.IdOrder,
                    TotalAmount = o.TotalAmount,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    IdUser = o.IdUser,
                    OrderDetails = o.OrderDetails != null
                        ? o.OrderDetails.Select(od => new OrderDetailDto
                          {
                              IdDetail = od.IdDetail,
                              IdProduct = od.IdProduct,
                              ProductName = od.Product != null ? od.Product.Name : "Produit Inconnu",
                              UnitPrice = od.UnitPrice,
                              Quantity = od.Quantity
                          }).ToList()
                        : new List<OrderDetailDto>()
                })
                .ToListAsync();

            return Ok(orders);
        }

        // POST: api/orders
        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder(OrderCreateDto dto)
        {
            var userExists = await _context.Users.AnyAsync(u => u.IdUser == dto.IdUser && u.Active);
            if (!userExists)
            {
                return NotFound("Utilisateur non trouvé.");
            }

            var cart = await _context.Cart
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.IdUser == dto.IdUser);

            if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
            {
                return BadRequest("Le panier de l'utilisateur est vide.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var orderDetails = new List<OrderDetail>();
                decimal totalAmount = 0;

                foreach (var item in cart.CartItems)
                {
                    var product = item.Product;
                    if (product == null || !product.Active)
                    {
                        return BadRequest($"Le produit ID {item.IdProduct} n'existe pas ou n'est plus actif.");
                    }

                    if (product.Quantity < item.Quantity)
                    {
                        return BadRequest($"Stock insuffisant pour le produit '{product.Name}'. Stock disponible: {product.Quantity}, Demandé: {item.Quantity}.");
                    }

                    product.Quantity -= item.Quantity;

                    var detail = new OrderDetail
                    {
                        IdProduct = item.IdProduct,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price
                    };

                    orderDetails.Add(detail);
                    totalAmount += product.Price * item.Quantity;
                }

                var order = new Order
                {
                    IdUser = dto.IdUser,
                    TotalAmount = totalAmount,
                    OrderDate = DateTime.UtcNow,
                    Status = "Pending",
                    OrderDetails = orderDetails
                };

                _context.Orders.Add(order);
                _context.CartItems.RemoveRange(cart.CartItems);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var responseDto = new OrderDto
                {
                    IdOrder = order.IdOrder,
                    TotalAmount = order.TotalAmount,
                    OrderDate = order.OrderDate,
                    Status = order.Status,
                    IdUser = order.IdUser,
                    OrderDetails = order.OrderDetails.Select(od => new OrderDetailDto
                    {
                        IdDetail = od.IdDetail,
                        IdProduct = od.IdProduct,
                        ProductName = _context.Products.Find(od.IdProduct)?.Name ?? "Produit Inconnu",
                        UnitPrice = od.UnitPrice,
                        Quantity = od.Quantity
                    }).ToList()
                };

                return CreatedAtAction(nameof(GetOrder), new { id = order.IdOrder }, responseDto);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Une erreur est survenue lors de la création de la commande : {ex.Message}");
            }
        }

        // PUT: api/orders/5/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, OrderStatusUpdateDto dto)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound("Commande non trouvée.");
            }

            var validStatuses = new[] { "Pending", "Processing", "Shipped", "Delivered", "Cancelled" };
            if (!validStatuses.Contains(dto.Status))
            {
                return BadRequest("Statut invalide. Les statuts valides sont : Pending, Processing, Shipped, Delivered, Cancelled.");
            }

            order.Status = dto.Status;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
