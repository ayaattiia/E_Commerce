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
    public class ReviewsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReviewsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/reviews/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewDto>> GetReview(int id)
        {
            var review = await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Product)
                .FirstOrDefaultAsync(r => r.IdReview == id);

            if (review == null)
            {
                return NotFound("Avis non trouvé.");
            }

            var dto = new ReviewDto
            {
                IdReview = review.IdReview,
                Rating = review.Rating,
                Comment = review.Comment,
                ReviewDate = review.ReviewDate,
                IdUser = review.IdUser,
                UserFullName = review.User != null ? $"{review.User.FirstName} {review.User.LastName}" : "Utilisateur Anonyme",
                IdProduct = review.IdProduct,
                ProductName = review.Product?.Name
            };

            return Ok(dto);
        }

        // GET: api/reviews/product/5
        [HttpGet("product/{productId}")]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetProductReviews(int productId)
        {
            var productExists = await _context.Products.AnyAsync(p => p.IdProduct == productId && p.Active);
            if (!productExists)
            {
                return NotFound("Produit non trouvé.");
            }

            var reviews = await _context.Reviews
                .Where(r => r.IdProduct == productId)
                .Include(r => r.User)
                .Include(r => r.Product)
                .Select(r => new ReviewDto
                {
                    IdReview = r.IdReview,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    ReviewDate = r.ReviewDate,
                    IdUser = r.IdUser,
                    UserFullName = r.User != null ? $"{r.User.FirstName} {r.User.LastName}" : "Utilisateur Anonyme",
                    IdProduct = r.IdProduct,
                    ProductName = r.Product != null ? r.Product.Name : "Produit Inconnu"
                })
                .ToListAsync();

            return Ok(reviews);
        }

        // POST: api/reviews
        [HttpPost]
        public async Task<ActionResult<ReviewDto>> CreateReview(ReviewCreateDto dto)
        {
            var userExists = await _context.Users.AnyAsync(u => u.IdUser == dto.IdUser && u.Active);
            if (!userExists)
            {
                return NotFound("Utilisateur non trouvé.");
            }

            var productExists = await _context.Products.AnyAsync(p => p.IdProduct == dto.IdProduct && p.Active);
            if (!productExists)
            {
                return NotFound("Produit non trouvé.");
            }

            if (dto.Rating < 1 || dto.Rating > 5)
            {
                return BadRequest("La note doit être comprise entre 1 et 5.");
            }

            var review = new Review
            {
                Rating = dto.Rating,
                Comment = dto.Comment,
                IdUser = dto.IdUser,
                IdProduct = dto.IdProduct,
                ReviewDate = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            var user = await _context.Users.FindAsync(review.IdUser);
            var product = await _context.Products.FindAsync(review.IdProduct);

            var responseDto = new ReviewDto
            {
                IdReview = review.IdReview,
                Rating = review.Rating,
                Comment = review.Comment,
                ReviewDate = review.ReviewDate,
                IdUser = review.IdUser,
                UserFullName = user != null ? $"{user.FirstName} {user.LastName}" : "Utilisateur Anonyme",
                IdProduct = review.IdProduct,
                ProductName = product?.Name
            };

            return CreatedAtAction(nameof(GetReview), new { id = review.IdReview }, responseDto);
        }

        // DELETE: api/reviews/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return NotFound("Avis non trouvé.");
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
