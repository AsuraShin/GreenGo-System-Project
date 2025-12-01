using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenGoBackend.Data;
using GreenGoBackend.Models;

namespace GreenGoBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlacesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly string _imageBaseUrl = "https://localhost:7053"; // Your Port

        public PlacesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Places?search=manila&category=museum
        [HttpGet]
        public async Task<IActionResult> GetPlaces([FromQuery] string? search, [FromQuery] string? category)
        {
            var query = _context.Destinations
                .Include(d => d.Category) // Assuming you have a Category relation
                .AsQueryable();

            // 1. Filter by Search (Name or Location)
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(d => d.Name.Contains(search) || d.City.Contains(search));
            }

            // 2. Filter by Category
            if (!string.IsNullOrEmpty(category) && category != "All")
            {
                query = query.Where(d => d.Category.CategoryName == category);
            }

            var places = await query
                .Select(d => new
                {
                    Id = d.DestinationId,
                    d.Name,
                    d.City,
                    d.Description,
                    d.EntranceFee, // or EntranceFee
                    Rating = d.AverageRating,
                    Reviews = d.TotalReviews,
                    CategoryName = d.Category != null ? d.Category.CategoryName : "Attraction", // <--- SAFE CHECK
                    // Handle first image from list or string
                    Image = string.IsNullOrEmpty(d.Photos) ? null : _imageBaseUrl + d.Photos
                })
                .ToListAsync();

            return Ok(places);
        }

        // GET: api/Places/categories
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Categories
                .Select(c => new { c.CategoryId, c.CategoryName })
                .ToListAsync();
            return Ok(categories);
        }



        //For the chatbot

        // GET: api/Places/5 (For Chatbot & Public Details)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlaceDetails(int id)
        {
            var d = await _context.Destinations
                .Include(x => x.Activities) // Include Activities for the bot!
                .Include(x => x.Location)
                .FirstOrDefaultAsync(x => x.DestinationId == id);

            if (d == null) return NotFound();

            // Return a safe DTO (No sensitive data)
            return Ok(new
            {
                d.DestinationId,
                d.Name,
                d.City,
                d.Address,
                d.Description,
                d.EntranceFee,
                PriceLabel = d.EntranceFee > 0 ? $"₱{d.EntranceFee:N0}" : "Free",
                d.HoursDaily,

                // Send list of activities to the bot
                Activities = d.Activities.Select(a => new
                {
                    a.ActivityName,
                    Price = a.Fee > 0 ? $"₱{a.Fee:N0}" : "Free"
                }).ToList()
            });
        }


    }
}