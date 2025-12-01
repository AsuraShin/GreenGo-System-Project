using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using GreenGoBackend.Data;
using GreenGoBackend.Models;
using GreenGoBackend.Services; // Ensure this namespace matches where IEmailService is

namespace GreenGoBackend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService; // Interface for your email service
        private readonly string _imageBaseUrl = "https://localhost:7053";

        // CONSTRUCTOR: Injecting DbContext and EmailService
        public ReservationsController(ApplicationDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET: api/Reservations (My Bookings List)
        [HttpGet]
        public async Task<IActionResult> GetMyBookings()
        {
            var userId = GetUserId();
            if (userId == 0) return Unauthorized();

            var bookings = await _context.Reservations
                .Include(r => r.Destination)
                .Include(r => r.ReservationActivities)
                    .ThenInclude(ra => ra.Activity)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.ReservationDate)
                .Select(r => new
                {
                    Id = r.ReservationId,
                    r.DestinationId,
                    Name = r.ReservationActivities.Any() ? r.Destination.Name + " + Activities" : r.Destination.Name,
                    Location = r.Destination.City,
                    Image = string.IsNullOrEmpty(r.Destination.Photos) ? null : _imageBaseUrl + r.Destination.Photos,
                    Rating = r.Destination.AverageRating,
                    Reviews = r.Destination.TotalReviews,
                    Description = r.Destination.Description,
                    Status = r.Status ?? "ongoing",
                    BookingId = "BK-" + r.ReservationId.ToString("D6"),
                    DateBooked = r.CreatedAt.ToString("MMMM dd, yyyy"),
                    VisitDate = r.ReservationDate.ToString("MMMM dd, yyyy"),
                    Time = r.ReservationTime,
                    Guests = r.NumberOfParticipants + " Guests"
                })
                .ToListAsync();

            return Ok(bookings);
        }

        // GET: api/Reservations/5 (Single Details)
        [HttpGet("{id}")]
        public async Task<ActionResult<Reservation>> GetReservation(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Destination)
                .Include(r => r.User)
                .Include(r => r.ReservationActivities)
                    .ThenInclude(ra => ra.Activity)
                .FirstOrDefaultAsync(r => r.ReservationId == id);

            if (reservation == null) return NotFound(new { message = "Reservation not found" });

            return reservation;
        }

        // POST: api/Reservations (Create)
        [HttpPost]
        public async Task<IActionResult> CreateReservation([FromBody] Reservation reservation)
        {
            var userId = GetUserId();
            if (userId == 0) return Unauthorized();

  
            var destination = await _context.Destinations.FindAsync(reservation.DestinationId);
            if (destination == null) return BadRequest("Destination not found");

    
            reservation.UserId = userId;
            reservation.CreatedAt = DateTime.Now;
            reservation.QrCode = $"QR-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";


            if (destination.EntranceFee == 0 || destination.EntranceFee == 0) 
            {
                reservation.Status = "Completed";
            }
            else
            {
                reservation.Status = "Pending"; 
            }

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Booking successful!", id = reservation.ReservationId, status = reservation.Status });
        }

        // PATCH: api/Reservations/5/status (Update Status)
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateReservationStatus(int id, [FromBody] string status)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return NotFound();

            reservation.Status = status;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Reservations/5/activity
        [HttpDelete("{id}/activity")]
        public async Task<IActionResult> RemoveActivity(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.ReservationActivities)
                .FirstOrDefaultAsync(r => r.ReservationId == id);

            if (reservation == null) return NotFound(new { message = "Reservation not found" });

            if (reservation.ReservationActivities != null && reservation.ReservationActivities.Any())
            {
                _context.ReservationActivities.RemoveRange(reservation.ReservationActivities);
            }
            reservation.ActivityId = null; // Legacy clear

            await _context.SaveChangesAsync();
            return Ok(new { message = "Activities removed successfully" });
        }

      
        // NEW: SEND OTP (Using IEmailService)

        public class OtpRequest
        { 
            public string? Email { get; set; }
        }
        [HttpPost("{id}/send-otp")]
        public async Task<IActionResult> SendPaymentOtp(int id, [FromBody] OtpRequest request)
        {
            var reservation = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Destination)
                .FirstOrDefaultAsync(r => r.ReservationId == id);

            if (reservation == null) return NotFound(new { message = "Reservation not found" });

            //  Determine which email to use
            // If the frontend sent an email, use it. Otherwise, use the User's account email.
            string targetEmail = !string.IsNullOrEmpty(request?.Email)
                                 ? request.Email
                                 : reservation.User.Email;

            //  Generate 4-digit OTP
            var random = new Random();
            var otp = random.Next(1000, 9999).ToString();

            // Save to Database
            reservation.VerificationCode = otp;
            reservation.VerificationCodeExpiry = DateTime.Now.AddMinutes(15);
            await _context.SaveChangesAsync();

            //  Email Body
            string subject = "GreenGo - Payment Verification";
            string body = $@"
    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
        <div style='background: #8fb91c; padding: 20px; text-align: center;'>
            <h1 style='color: white; margin: 0;'>Confirm Your Payment</h1>
        </div>
        <div style='padding: 30px; background: #f9f9f9;'>
            <h2 style='color: #333;'>Payment Verification</h2>
            <p style='color: #666; font-size: 16px;'>
                You are completing a booking for <strong>{reservation.Destination.Name}</strong>. 
                Please verify your payment using the code below:
            </p>
            <div style='background: white; padding: 20px; text-align: center; margin: 20px 0; border-radius: 8px; border: 1px dashed #8fb91c;'>
                <h1 style='color: #8fb91c; font-size: 48px; margin: 0; letter-spacing: 10px;'>{otp}</h1>
            </div>
            <p style='color: #666; font-size: 14px;'>
                This code will expire in <strong>15 minutes</strong>.
            </p>
        </div>
    </div>";

            //  Send
            try
            {
                await _emailService.SendEmailAsync(targetEmail, subject, body);
                return Ok(new { message = $"Verification code sent to {targetEmail}", expiresIn = "15 minutes" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to send email: " + ex.Message });
            }
        }


        // POST: api/Reservations/5/verify-otp
        [HttpPost("{id}/verify-otp")]
        public async Task<IActionResult> VerifyPaymentOtp(int id, [FromBody] string code)
        {
            if (string.IsNullOrEmpty(code)) return BadRequest(new { message = "Code is required" });

            // Clean inputs (handle if frontend sends JSON object vs raw string)
            code = code.Trim().Replace("\"", "");

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return NotFound(new { message = "Reservation not found" });

            if (reservation.VerificationCode != code)
            {
                return BadRequest("Invalid verification code.");
            }

            if (reservation.VerificationCodeExpiry < DateTime.Now)
            {
                return BadRequest("Verification code has expired. Please resend.");
            }

            reservation.VerificationCode = null; // Clear code
            await _context.SaveChangesAsync();

            return Ok(new { message = "Code verified" });
        }

        // Helper Method
        private int GetUserId()
        {
            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idStr, out int id) ? id : 0;
        }
        // GET: api/Reservations/Admin
        [HttpGet("Admin")]
        public async Task<IActionResult> GetAllReservations()
        {
            var rawData = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Destination)
                .Include(r => r.ReservationActivities)
                    .ThenInclude(ra => ra.Activity)
                .OrderByDescending(r => r.ReservationDate)
                .ToListAsync();

            var bookings = rawData.Select(r =>
            {
                // --- FIX 1: UNIVERSAL SAFE CAST ---
                // By casting to (decimal?) first, this line works whether EntranceFee is nullable or not.
                decimal entranceFee = (decimal?)r.Destination.EntranceFee ?? 0m;
                decimal entranceTotal = entranceFee * r.NumberOfParticipants;

                decimal activitiesTotal = 0;
                if (r.ReservationActivities != null)
                {
                    // --- FIX 2: UNIVERSAL SAFE CAST FOR ACTIVITIES ---
                    activitiesTotal = r.ReservationActivities.Sum(ra => ((decimal?)ra.Activity.Fee ?? 0m) * ra.Quantity);
                }

                decimal grandTotal = entranceTotal + activitiesTotal;

                // --- TIME FORMATTING ---
                string formattedTime = "Whole Day";
                if (r.ReservationTime.HasValue)
                {
                    formattedTime = DateTime.Today.Add(r.ReservationTime.Value).ToString("h:mm tt");
                }

                return new
                {
                    Id = r.ReservationId,
                    CustomerName = r.User.FullName ?? r.User.Username,
                    Email = r.User.Email,
                    Phone = r.User.PhoneNumber ?? "N/A",
                    Destination = r.Destination.Name,
                    DestinationType = "Attraction",
                    VisitDate = r.ReservationDate.ToString("MMMM dd, yyyy"),
                    TimeSlot = formattedTime,
                    Tickets = r.ReservationActivities.Any()
                              ? string.Join(", ", r.ReservationActivities.Select(a => a.Activity.ActivityName + " x" + a.Quantity))
                              : $"Entrance Only ({r.NumberOfParticipants} pax)",
                    PaymentMethod = "Online Payment",
                    TotalAmount = grandTotal,
                    Status = r.Status ?? "pending"
                };
            });

            return Ok(bookings);
        }

        [HttpPatch("{id}/payment-success")]
        public async Task<IActionResult> MarkPaymentSuccess(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.ReservationId == id);

            if (reservation == null) return NotFound();

            // 1. Force Status to Pending (Awaiting Admin Approval)
            reservation.Status = "Pending";

            // 2. Save Changes (No Email Logic to avoid new errors)
            await _context.SaveChangesAsync();

            return Ok(new { message = "Payment recorded. Status set to Pending." });
        }

    }
}