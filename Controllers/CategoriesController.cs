using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenGoBackend.Data;
using GreenGoBackend.Models;

namespace GreenGoBackend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetCategories()
        {
            var categories = await _context.Categories
                .Include(c => c.Destinations) // Include to count them
                .Select(c => new
                {
                    Id = c.CategoryId,
                    Name = c.CategoryName,
                    Description = c.Description,
                    Status = c.IsActive ? "Active" : "Inactive",
                    DateCreated = c.CreatedAt.ToString("MM-dd-yyyy"),
                    Destinations = c.Destinations.Count() // Count destinations in this category
                })
                .ToListAsync();

            return Ok(categories);
        }

        // POST: api/Categories
        [HttpPost]
        public async Task<ActionResult<Category>> CreateCategory([FromBody] Category category)
        {
            // Optional: Validate
            if (string.IsNullOrEmpty(category.CategoryName))
                return BadRequest(new { message = "Category Name is required." });

            // Set defaults if missing
            if (category.CreatedAt == default) category.CreatedAt = DateTime.Now;

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Category created successfully", id = category.CategoryId });
        }

        // PUT: api/Categories/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] Category category)
        {
            var existing = await _context.Categories.FindAsync(id);
            if (existing == null) return NotFound(new { message = "Category not found" });

            existing.CategoryName = category.CategoryName;
            existing.Description = category.Description;
            existing.IsActive = category.IsActive;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Category updated successfully" });
        }

        // DELETE: api/Categories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound(new { message = "Category not found" });

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Category deleted successfully" });
        }
    }
}