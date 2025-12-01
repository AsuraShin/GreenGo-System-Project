using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using GreenGoBackend.Data;
using GreenGoBackend.Models;

namespace GreenGoBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly string _imageBaseUrl = "https://localhost:7053";

        public ReviewsController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingReviews()
        {
            var userId = GetUserId();
            var today = DateTime.Today;

            var pending = await _context.Reservations
                .Include(r => r.Destination)
                .Where(r => r.UserId == userId 
                            && (r.Status == "Completed" || (r.Status == "Confirmed" && r.ReservationDate < today))
                            && !_context.Reviews.Any(rv => rv.ReservationId == r.ReservationId))
                .Select(r => new
                {
                    r.ReservationId,
                    r.DestinationId,
                    DestinationName = r.Destination.Name,
                    Location = r.Destination.City,
                    VisitDate = r.ReservationDate.ToString("MMMM dd, yyyy"),
                    Image = string.IsNullOrEmpty(r.Destination.Photos) ? null : _imageBaseUrl + r.Destination.Photos
                })
                .ToListAsync();

            return Ok(pending);
        }

        [HttpGet("destination/{destinationId}")]
        public async Task<IActionResult> GetDestinationReviews(int destinationId)
        {
            var reviews = await _context.Reviews
                .Include(r => r.User) 
                .Where(r => r.DestinationId == destinationId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new
                {
                    r.ReviewId,
                    r.Rating,
                    Comment = r.ReviewText,
                    Date = r.CreatedAt.ToString("MMM dd, yyyy"),
                    ReviewerName = r.User.FullName ?? r.User.Username, 
                    ReviewerAvatar = r.User.ProfilePictureUrl ?? null
                })
                .ToListAsync();

            return Ok(reviews);
        }

        [Authorize]
        [HttpGet("history")]
        public async Task<IActionResult> GetReviewHistory()
        {
            var userId = GetUserId();

            var reviews = await _context.Reviews
                .Include(r => r.Destination)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new
                {
                    r.ReviewId,
                    r.ReservationId,
                    r.Rating,
                    Comment = r.ReviewText,
                    DestinationName = r.Destination.Name,
                    Location = r.Destination.City,
                    VisitDate = r.VisitDate.HasValue ? r.VisitDate.Value.ToString("MMMM dd, yyyy") : "N/A",
                    Image = string.IsNullOrEmpty(r.Destination.Photos) ? null : _imageBaseUrl + r.Destination.Photos
                })
                .ToListAsync();

            return Ok(reviews);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> SubmitReview([FromBody] ReviewDto dto)
        {
            var userId = GetUserId();

            var reservation = await _context.Reservations.FindAsync(dto.ReservationId);
            if (reservation == null || reservation.UserId != userId) 
                return BadRequest("Invalid reservation.");

            var review = new Review
            {
                UserId = userId,
                DestinationId = reservation.DestinationId,
                ReservationId = dto.ReservationId,
                Rating = dto.Rating,
                ReviewText = dto.Comment,
                VisitDate = reservation.ReservationDate,
                CreatedAt = DateTime.Now
            };

            _context.Reviews.Add(review);
            
            if(reservation.Status == "Confirmed") reservation.Status = "Completed";

            await _context.SaveChangesAsync();
            
            await UpdateDestinationRating(reservation.DestinationId);

            return Ok(new { message = "Review submitted successfully" });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var userId = GetUserId();
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.ReviewId == id && r.UserId == userId);
            
            if (review == null) return NotFound();

            int destId = review.DestinationId;
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            await UpdateDestinationRating(destId); // Recalculate
            return Ok(new { message = "Deleted" });
        }

        
        private int GetUserId()
        {
            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idStr, out int id) ? id : 0;
        }

        private async Task UpdateDestinationRating(int destinationId)
        {
            var destination = await _context.Destinations.FindAsync(destinationId);
            if (destination != null)
            {
                var reviews = await _context.Reviews.Where(r => r.DestinationId == destinationId).ToListAsync();
                if (reviews.Any())
                {
                    destination.AverageRating = (decimal)reviews.Average(r => r.Rating);
                    destination.TotalReviews = reviews.Count;
                }
                else
                {
                    destination.AverageRating = 0;
                    destination.TotalReviews = 0;
                }
                await _context.SaveChangesAsync();
            }
        }

       
        [HttpGet("top")]
        public async Task<IActionResult> GetTopReviews()
        {
            var reviews = await _context.Reviews
                .Include(r => r.User)
                .OrderByDescending(r => r.Rating) 
                .ThenByDescending(r => r.CreatedAt) 
                .Take(3)
                .Select(r => new
                {
                    r.ReviewText,
                    Rating = r.Rating,
                    UserName = r.User.FullName ?? r.User.Username,
                    UserInitial = (r.User.FullName ?? r.User.Username).Substring(0, 1).ToUpper()
                })
                .ToListAsync();

            return Ok(reviews);
        }
    }

    public class ReviewDto
    {
        public int ReservationId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
    }
}