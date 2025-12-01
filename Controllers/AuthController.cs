using GreenGoBackend.Data;
using GreenGoBackend.Models;
using GreenGoBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net; 

namespace GreenGoBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public AuthController(ApplicationDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // POST: api/Auth/register
        [HttpPost("register")]
        public async Task<ActionResult<User>> Register(RegisterRequest request)
        {
            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            {
                return BadRequest(new { message = "Username already exists" });
            }

            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { message = "Email already exists" });
            }

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                // 🔒 HASHED
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                UserType = "registered",
                EmailVerified = false,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            user.Password = null;
            return CreatedAtAction("GetUser", "Users", new { id = user.UserId }, user);
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.UsernameOrEmail || u.Email == request.UsernameOrEmail);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }

            bool isPasswordValid = false;

            // Check A: Is it a Hash?
            if (user.Password.StartsWith("$2a$") || user.Password.StartsWith("$2b$") || user.Password.StartsWith("$2y$"))
            {
                try
                {
                    isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);
                }
                catch { isPasswordValid = false; }
            }
            // Check B: Is it Plain Text? (Legacy support)
            else
            {
                if (user.Password == request.Password) isPasswordValid = true;
            }

            if (!isPasswordValid)
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }

            // Update last login
            user.LastLogin = DateTime.Now;
            await _context.SaveChangesAsync();

            // Generate Token
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes("ThisIsASecretKeyForDevelopmentOnly123456789");
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.UserType)
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return Ok(new LoginResponse
            {
                Token = tokenString,
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                UserType = user.UserType,
                EmailVerified = user.EmailVerified,
                Message = "Login successful"
            });
        }

        // GET: api/Auth/check-username
        [HttpGet("check-username")]
        public async Task<ActionResult<bool>> CheckUsername([FromQuery] string username)
        {
            var exists = await _context.Users.AnyAsync(u => u.Username == username);
            return Ok(new { exists, available = !exists });
        }

        // GET: api/Auth/check-email
        [HttpGet("check-email")]
        public async Task<ActionResult<bool>> CheckEmail([FromQuery] string email)
        {
            var exists = await _context.Users.AnyAsync(u => u.Email == email);
            return Ok(new { exists, available = !exists });
        }

        // POST: api/Auth/forgot-password
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                return Ok(new { message = "If that email exists, a reset code has been sent." });
            }

            var random = new Random();
            var otp = random.Next(1000, 9999).ToString();

            user.OtpCode = otp;
            user.OtpExpiry = DateTime.Now.AddMinutes(15);
            await _context.SaveChangesAsync();

            try
            {
                // ... (Your Email Body Logic - Kept short for brevity) ...
                string subject = "GreenGo - Password Reset Code";
                string body = $"Your reset code is: <b>{otp}</b>";
                await _emailService.SendEmailAsync(email, subject, body);

                return Ok(new { message = "Password reset code sent", otp = otp, email = email });
            }
            catch (Exception ex)
            {
                return Ok(new { message = "If that email exists, a reset code has been sent." });
            }
        }

        // POST: api/Auth/verify-reset-code
        [HttpPost("verify-reset-code")]
        public async Task<IActionResult> VerifyResetCode(VerifyResetCodeRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null) return NotFound(new { message = "User not found" });

            if (user.OtpExpiry == null || user.OtpExpiry < DateTime.Now)
                return BadRequest(new { message = "Reset code expired." });

            if (user.OtpCode != request.OtpCode)
                return BadRequest(new { message = "Invalid reset code" });

            return Ok(new { message = "Reset code verified", email = user.Email });
        }

        // POST: api/Auth/reset-password
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null) return NotFound(new { message = "User not found" });

            if (user.OtpCode != request.OtpCode || user.OtpExpiry < DateTime.Now)
                return BadRequest(new { message = "Invalid or expired reset code" });

            // 🔒 HASHED
            user.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

            user.OtpCode = null;
            user.OtpExpiry = null;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Password reset successfully" });
        }

        // POST: api/Auth/send-verification
        [HttpPost("send-verification")]
        public async Task<IActionResult> SendVerificationEmail([FromBody] string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return NotFound(new { message = "User not found" });
            if (user.EmailVerified) return BadRequest(new { message = "Email already verified" });

            var random = new Random();
            var otp = random.Next(1000, 9999).ToString();

            user.OtpCode = otp;
            user.OtpExpiry = DateTime.Now.AddMinutes(15);
            await _context.SaveChangesAsync();

            // Send Email Logic...
            return Ok(new { message = "Verification code sent", expiresIn = "15 minutes" });
        }

        // POST: api/Auth/verify-email
        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail(VerifyEmailRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null) return NotFound(new { message = "User not found" });
            if (user.EmailVerified) return BadRequest(new { message = "Email already verified" });

            if (user.OtpExpiry == null || user.OtpExpiry < DateTime.Now)
                return BadRequest(new { message = "Code expired." });

            if (user.OtpCode != request.OtpCode)
                return BadRequest(new { message = "Invalid code" });

            user.EmailVerified = true;
            user.OtpCode = null;
            user.OtpExpiry = null;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Email verified successfully" });
        }

        // POST: api/Auth/change-password
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
                return Unauthorized("Invalid Token.");

            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound("User not found.");

            // Verify Old Password (Hash-safe)
            bool isCorrect = false;
            try { isCorrect = BCrypt.Net.BCrypt.Verify(request.OldPassword, user.Password); }
            catch { if (user.Password == request.OldPassword) isCorrect = true; }

            if (!isCorrect) return BadRequest(new { message = "Incorrect old password." });

            // 🔒 HASHED
            user.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Password updated successfully." });
        }

        // DELETE: api/Auth/delete-account
        [HttpDelete("delete-account")]
        [Authorize]
        public async Task<IActionResult> DeleteAccount()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
                return Unauthorized("Invalid Token.");

            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound("User not found.");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Account deleted successfully." });
        }

        // POST: api/Auth/register-admin
        [HttpPost("register-admin")]
        public async Task<ActionResult<User>> RegisterAdmin(RegisterRequest request)
        {
            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
                return BadRequest(new { message = "Username already in use" });

            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                return BadRequest(new { message = "Email already in use" });

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                // 🔒 HASHED (Crucial for Admin)
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                UserType = "admin",
                EmailVerified = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            user.Password = null;
            return Ok(new { message = "Admin account created successfully", userId = user.UserId });
        }
    }

    public class RegisterRequest { public string Username { get; set; } public string Email { get; set; } public string Password { get; set; } public string? FullName { get; set; } public string? PhoneNumber { get; set; } }
    public class LoginRequest { public string UsernameOrEmail { get; set; } public string Password { get; set; } }
    public class LoginResponse { public string Token { get; set; } public int UserId { get; set; } public string Username { get; set; } public string Email { get; set; } public string? FullName { get; set; } public string UserType { get; set; } public bool EmailVerified { get; set; } public string Message { get; set; } }
    public class VerifyResetCodeRequest { public string Email { get; set; } public string OtpCode { get; set; } }
    public class ResetPasswordRequest { public string Email { get; set; } public string OtpCode { get; set; } public string NewPassword { get; set; } }
    public class VerifyEmailRequest { public string Email { get; set; } public string OtpCode { get; set; } }
    public class ChangePasswordRequest { public string OldPassword { get; set; } public string NewPassword { get; set; } }
}