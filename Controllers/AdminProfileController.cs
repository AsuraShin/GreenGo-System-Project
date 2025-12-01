using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using GreenGoBackend.Data;
using GreenGoBackend.Models;
using BCrypt.Net;

namespace GreenGoBackend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminProfileController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment; // 1. Add Environment for file saving

        // 2. Inject Environment in Constructor
        public AdminProfileController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: api/AdminProfile/me
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = GetUserId();
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound(new { message = "User not found" });

            var names = (user.FullName ?? "").Split(' ', 2);
            var firstName = names.Length > 0 ? names[0] : user.Username;
            var lastName = names.Length > 1 ? names[1] : "";

            return Ok(new
            {
                FirstName = firstName,
                LastName = lastName,
                DateOfBirth = user.DateOfBirth?.ToString("yyyy-MM-dd"),
                Email = user.Email,
                PhoneNumber = user.PhoneNumber ?? "",
                Role = user.UserType,
                ProfilePicture = user.ProfilePictureUrl ?? "https://via.placeholder.com/120",
                Province = user.Country ?? "Metro Manila",
                City = "Quezon City",
                PostalCode = "1100"
            });
        }

        // PUT: api/AdminProfile/update (Text Data)
        [HttpPut("update")]
        public async Task<IActionResult> UpdateProfile([FromBody] AdminProfileDto dto)
        {
            var userId = GetUserId();
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            user.FullName = $"{dto.FirstName} {dto.LastName}".Trim();
            if (DateTime.TryParse(dto.DateOfBirth, out var dob)) user.DateOfBirth = dob;
            user.PhoneNumber = dto.PhoneNumber;
            user.Email = dto.Email;
            user.Country = dto.Province;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Profile updated successfully" });
        }

        // 3. NEW: POST api/AdminProfile/upload-image
        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadProfilePicture(IFormFile file)
        {
            var userId = GetUserId();
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            if (file == null || file.Length == 0) return BadRequest("No file uploaded.");

            // A. Create folder if missing: wwwroot/images/profiles
            string uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "profiles");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            // B. Create unique filename to prevent caching issues
            string uniqueFileName = $"admin_{userId}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // C. Save to server
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // D. Update DB with relative path
            string relativePath = $"/images/profiles/{uniqueFileName}";
            user.ProfilePictureUrl = relativePath;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Image uploaded", imageUrl = relativePath });
        }

        private int GetUserId()
        {
            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idStr, out int id) ? id : 0;
        }

        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var userId = GetUserId();
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound(new { message = "User not found" });

            bool isCorrect = false;

            // 1. Try checking as a Hash
            try
            {
                isCorrect = BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.Password);
            }
            catch
            {
                // 2. If Verify fails (e.g., DB has "admin123" instead of hash), check plain text
                if (user.Password == dto.CurrentPassword) isCorrect = true;
            }

            if (!isCorrect) return BadRequest(new { message = "Incorrect current password." });

            // 3. Save as Hash
            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Password changed successfully." });
        }

        // DTO Class
        public class ChangePasswordDto
        {
            public string CurrentPassword { get; set; }
            public string NewPassword { get; set; }
        }
    }

    public class AdminProfileDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? DateOfBirth { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Province { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
    }


}