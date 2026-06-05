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
    public class CartsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CartsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/carts/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<CartDto>> GetCartByUserId(int userId)
        {
            var userExists = await _context.Users.AnyAsync(u => u.IdUser == userId && u.Active);
            if (!userExists)
            {
                return NotFound("Utilisateur non trouvé.");
            }

            var cart = await _context.Cart
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.IdUser == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    IdUser = userId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Cart.Add(cart);
                await _context.SaveChangesAsync();
            }

            var dto = new CartDto
            {
                IdCart = cart.IdCart,
                IdUser = cart.IdUser,
                CreatedAt = cart.CreatedAt,
                CartItems = cart.CartItems != null 
                    ? cart.CartItems.Select(ci => new CartItemDto
                      {
                          IdCartItem = ci.IdCartItem,
                          IdProduct = ci.IdProduct,
                          ProductName = ci.Product != null ? ci.Product.Name : "Produit Inconnu",
                          ProductPrice = ci.Product != null ? ci.Product.Price : 0,
                          ProductImageUrl = ci.Product?.ImageUrl,
                          Quantity = ci.Quantity
                      }).ToList()
                    : new List<CartItemDto>()
            };

            return Ok(dto);
        }

        // POST: api/carts/items
        [HttpPost("items")]
        public async Task<ActionResult<CartDto>> AddItemToCart(CartItemCreateDto dto)
        {
            var userExists = await _context.Users.AnyAsync(u => u.IdUser == dto.IdUser && u.Active);
            if (!userExists)
            {
                return NotFound("Utilisateur non trouvé.");
            }

            var product = await _context.Products.FindAsync(dto.IdProduct);
            if (product == null || !product.Active)
            {
                return NotFound("Produit non trouvé ou inactif.");
            }

            if (dto.Quantity <= 0)
            {
                return BadRequest("La quantité doit être supérieure à 0.");
            }

            var cart = await _context.Cart
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.IdUser == dto.IdUser);

            if (cart == null)
            {
                cart = new Cart
                {
                    IdUser = dto.IdUser,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Cart.Add(cart);
                await _context.SaveChangesAsync();
            }

            var cartItem = cart.CartItems?.FirstOrDefault(ci => ci.IdProduct == dto.IdProduct);
            if (cartItem == null)
            {
                cartItem = new CartItem
                {
                    IdCart = cart.IdCart,
                    IdProduct = dto.IdProduct,
                    Quantity = dto.Quantity
                };
                _context.CartItems.Add(cartItem);
            }
            else
            {
                cartItem.Quantity += dto.Quantity;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(GetCartByUserId), new { userId = dto.IdUser });
        }

        // PUT: api/carts/items/5
        [HttpPut("items/{cartItemId}")]
        public async Task<IActionResult> UpdateCartItem(int cartItemId, CartItemUpdateDto dto)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem == null)
            {
                return NotFound("L'article du panier n'existe pas.");
            }

            if (dto.Quantity <= 0)
            {
                _context.CartItems.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = dto.Quantity;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/carts/items/5
        [HttpDelete("items/{cartItemId}")]
        public async Task<IActionResult> RemoveCartItem(int cartItemId)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem == null)
            {
                return NotFound("L'article du panier n'existe pas.");
            }

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/carts/user/5/clear
        [HttpDelete("user/{userId}/clear")]
        public async Task<IActionResult> ClearCart(int userId)
        {
            var cart = await _context.Cart
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.IdUser == userId);

            if (cart == null)
            {
                return NotFound("Panier non trouvé pour cet utilisateur.");
            }

            if (cart.CartItems != null && cart.CartItems.Any())
            {
                _context.CartItems.RemoveRange(cart.CartItems);
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }
    }
}
