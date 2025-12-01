using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenGoBackend.Data;
using GreenGoBackend.Models;

namespace GreenGoBackend.Controllers
{
    [Authorize] // Security: Protects all endpoints in this controller
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Users
        // Updated to format data for the Admin Table
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetUsers([FromQuery] string? userType = null)
        {
            var query = _context.Users.AsQueryable();

            // 1. Filter by Type (Existing logic)
            if (!string.IsNullOrEmpty(userType))
            {
                query = query.Where(u => u.UserType == userType);
            }
            else
            {
                // 2. NEW: Hide Admins by default so you don't see/delete yourself
                query = query.Where(u => u.UserType != "admin");
            }

            var users = await query
                .Select(u => new
                {
                    u.UserId,
                    u.Username,
                    u.Email,
                    // 3. Format Name: Use FullName if it exists, else Username
                    Name = string.IsNullOrEmpty(u.FullName) ? u.Username : u.FullName,
                    // 4. Format Phone: Default to "N/A"
                    Phone = u.PhoneNumber ?? "N/A",
                    // 5. Format Status: Logic for the Badge (Active/Inactive)
                    Status = u.EmailVerified ? "Active" : "Inactive",

                    u.UserType,
                    u.EmailVerified,
                    u.LastLogin,
                    u.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }

        // POST: api/Users/verify/5
        // NEW METHOD: Handles the "Verify" button click
        [HttpPost("verify/{id}")]
        public async Task<IActionResult> VerifyUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "User not found" });

            // Manually verify the user
            user.EmailVerified = true;
            await _context.SaveChangesAsync();

            return Ok(new { message = "User verified successfully" });
        }

        // --- EXISTING METHODS (Untouched) ---

        // GET: api/Users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetUser(int id)
        {
            var user = await _context.Users
                .Where(u => u.UserId == id)
                .Select(u => new
                {
                    u.UserId,
                    u.Username,
                    u.Email,
                    u.FullName,
                    u.PhoneNumber,
                    u.UserType,
                    u.EmailVerified,
                    u.LastLogin,
                    u.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            return user;
        }

        // PUT: api/Users/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, User user)
        {
            if (id != user.UserId)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }
    }
}