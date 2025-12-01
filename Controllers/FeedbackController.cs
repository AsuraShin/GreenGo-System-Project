using GreenGoBackend.Data;
using GreenGoBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace GreenGoBackend.Controllers
{
    // Assuming Feedback Model has: Id, Name, Contact, Email, Rating, Comment, Timestamp
    [Route("api/[controller]")]
    [ApiController]
    public class FeedbackController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FeedbackController(ApplicationDbContext context)
        {
            _context = context;
        }

        // DTO to receive data from frontend form
        public class FeedbackDto
        {
            public string? Name { get; set; }
            public string? Email { get; set; }
            public string? Phone { get; set; }
            public int Rating { get; set; }
            public string? Comment { get; set; }
        }

        // POST: api/Feedback
        [HttpPost]
        public async Task<IActionResult> SubmitFeedback([FromBody] FeedbackDto dto)
        {
            // Note: Since this is general feedback, we don't need [Authorize]

            if (string.IsNullOrWhiteSpace(dto.Comment) || dto.Rating < 1)
            {
                return BadRequest(new { message = "Rating and comments are required." });
            }

            // Create a new Feedback Entity (Assuming you have a Feedback model)
            var feedback = new Feedback
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = DateTime.Now
                // Status = "New" (if needed for Admin review)
            };

            _context.Feedback.Add(feedback); // Assuming DbContext has DbSet<Feedback>
            await _context.SaveChangesAsync();

            return Ok(new { message = "Feedback submitted successfully." });
        }

        // GET: api/Feedback/recent
        [HttpGet("recent")]
        public async Task<IActionResult> GetRecentFeedback()
        {
            var recentFeedback = await _context.Feedback
                .OrderByDescending(f => f.CreatedAt)
                .Take(3)  // Get top 3 most recent
                .Where(f => f.Rating >= 4)  // Optional: Only show 4-5 star reviews
                .Select(f => new
                {
                    f.Name,
                    f.Rating,
                    f.Comment,
                    f.CreatedAt
                })
                .ToListAsync();

            return Ok(recentFeedback);
        }
    }
}