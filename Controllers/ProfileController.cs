using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using GreenGoBackend.Data;
using GreenGoBackend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http; // Needed for IFormFile
using System.IO; // Needed for file saving

namespace GreenGoBackend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment; // To find wwwroot

        // Inject Environment to find the folder path
        public ProfileController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: api/profile
        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
                return Unauthorized("Invalid Token.");

            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound("User not found.");

            var profileDto = new UserProfileDto
            {
                FullName = user.FullName ?? "",
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber ?? "",
                Title = user.Title ?? "",
                DateOfBirth = user.DateOfBirth,
                Country = user.Country ?? "",

                // NEW: Send the image URL (or null)
                ProfilePictureUrl = user.ProfilePictureUrl
            };

            return Ok(profileDto);
        }

        // PUT: api/profile (Update Info)
        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] UserProfileDto model)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
                return Unauthorized("Invalid Token.");

            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound("User not found.");

            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;
            user.Title = model.Title;
            user.DateOfBirth = model.DateOfBirth;
            user.Country = model.Country;
            // We don't update ProfilePictureUrl here, we use the upload method below

            await _context.SaveChangesAsync();
            return Ok(new { message = "Profile updated successfully!" });
        }

        // POST: api/profile/upload-image
        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadProfilePicture(IFormFile file)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
                return Unauthorized("Invalid Token.");

            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            // 1. Create folder if it doesn't exist
            string uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "profiles");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // 2. Create unique filename (e.g., "profile_45_guid.jpg")
            string uniqueFileName = $"profile_{userId}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // 3. Save file to server
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // 4. Update Database Path
            // We store the relative path: "/images/profiles/filename.jpg"
            var user = await _context.Users.FindAsync(userId);
            string relativePath = $"/images/profiles/{uniqueFileName}";

            user.ProfilePictureUrl = relativePath;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Image uploaded", imageUrl = relativePath });
        }


    }
}