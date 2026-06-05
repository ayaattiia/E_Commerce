using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(
            [FromQuery] int? categoryId = null,
            [FromQuery] string? search = null)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Where(p => p.Active);

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.IdCategory == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search) || (p.Description != null && p.Description.Contains(search)));
            }

            var products = await query
                .Select(p => new ProductDto
                {
                    IdProduct = p.IdProduct,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    ImageUrl = p.ImageUrl,
                    Active = p.Active,
                    IdCategory = p.IdCategory,
                    CategoryName = p.Category != null ? p.Category.Name : null
                })
                .ToListAsync();

            return Ok(products);
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.IdProduct == id);

            if (product == null || !product.Active)
            {
                return NotFound("Produit non trouvé.");
            }

            var dto = new ProductDto
            {
                IdProduct = product.IdProduct,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Quantity = product.Quantity,
                ImageUrl = product.ImageUrl,
                Active = product.Active,
                IdCategory = product.IdCategory,
                CategoryName = product.Category != null ? product.Category.Name : null
            };

            return Ok(dto);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<ProductDto>> CreateProduct(ProductCreateDto dto)
        {
            var categoryExists = await _context.Categories.AnyAsync(c => c.IdCategory == dto.IdCategory && c.Active);
            if (!categoryExists)
            {
                return BadRequest("La catégorie spécifiée n'existe pas.");
            }

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Quantity = dto.Quantity,
                ImageUrl = dto.ImageUrl,
                IdCategory = dto.IdCategory,
                Active = true
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var category = await _context.Categories.FindAsync(product.IdCategory);

            var responseDto = new ProductDto
            {
                IdProduct = product.IdProduct,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Quantity = product.Quantity,
                ImageUrl = product.ImageUrl,
                Active = product.Active,
                IdCategory = product.IdCategory,
                CategoryName = category?.Name
            };

            return CreatedAtAction(nameof(GetProduct), new { id = product.IdProduct }, responseDto);
        }

        // PUT: api/products/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, ProductCreateDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound("Produit non trouvé.");
            }

            var categoryExists = await _context.Categories.AnyAsync(c => c.IdCategory == dto.IdCategory && c.Active);
            if (!categoryExists)
            {
                return BadRequest("La catégorie spécifiée n'existe pas.");
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Quantity = dto.Quantity;
            product.ImageUrl = dto.ImageUrl;
            product.IdCategory = dto.IdCategory;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound("Produit non trouvé.");
            }

            product.Active = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
