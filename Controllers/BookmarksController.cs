using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using GreenGoBackend.Data;
using GreenGoBackend.Models;

namespace GreenGoBackend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BookmarksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BookmarksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/bookmarks
        // Get list of saved places for the logged-in user
        [HttpGet]
        public async Task<IActionResult> GetUserBookmarks()
        {
            var userId = GetUserId();
            if (userId == 0) return Unauthorized();

            var bookmarks = await _context.Bookmarks
                .Include(b => b.Destination)
                .Where(b => b.UserId == userId)
                .Select(b => new
                {
                    b.BookmarkId,
                    b.DestinationId,
                    b.Destination.Name,
                    b.Destination.City,
                    b.Destination.Photos,
                    Price = b.Destination.EntranceFee,
                    // --- ADD THESE LINES FOR THE DESIGN ---
                    b.Destination.AverageRating,
                    b.Destination.TotalReviews,
                    b.Destination.Description,
                    // -------------------------------------
                    b.BookmarkedAt
                })
                .ToListAsync();

            return Ok(bookmarks);
        }

        // POST: api/bookmarks/toggle/5
        // If it exists -> Delete it. If it doesn't -> Add it.
        [HttpPost("toggle/{destinationId}")]
        public async Task<IActionResult> ToggleBookmark(int destinationId)
        {
            var userId = GetUserId();
            if (userId == 0) return Unauthorized();

            // Check if already bookmarked
            var existing = await _context.Bookmarks
                .FirstOrDefaultAsync(b => b.UserId == userId && b.DestinationId == destinationId);

            if (existing != null)
            {
                // REMOVE
                _context.Bookmarks.Remove(existing);
                await _context.SaveChangesAsync();
                return Ok(new { isBookmarked = false, message = "Removed from bookmarks" });
            }
            else
            {
                // ADD (Populate your specific columns)
                var bookmark = new Bookmark
                {
                    UserId = userId,
                    DestinationId = destinationId,
                    Status = "Active", // Setting default status
                    BookmarkedAt = DateTime.Now
                };
                _context.Bookmarks.Add(bookmark);
                await _context.SaveChangesAsync();
                return Ok(new { isBookmarked = true, message = "Added to bookmarks" });
            }
        }

        // GET: api/bookmarks/check/5
        // Used to color the heart icon when loading a page
        [HttpGet("check/{destinationId}")]
        public async Task<IActionResult> CheckStatus(int destinationId)
        {
            var userId = GetUserId();
            if (userId == 0) return Ok(new { isBookmarked = false });

            var exists = await _context.Bookmarks
                .AnyAsync(b => b.UserId == userId && b.DestinationId == destinationId);

            return Ok(new { isBookmarked = exists });
        }

        private int GetUserId()
        {
            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idStr, out int id) ? id : 0;
        }
    }
}