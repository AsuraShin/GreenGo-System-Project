using Microsoft.AspNetCore.Mvc;
using GreenGoBackend.Services;

[ApiController]
[Route("api/[controller]")]
public class OtpController : ControllerBase
{
    private readonly EmailService _emailService;

    public OtpController(EmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendOtp([FromBody] string email)
    {
        var otp = new Random().Next(100000, 999999).ToString();

        string subject = "Your GreenGo OTP Code";
        string body = $"<h3>Your OTP Code is:</h3><h2>{otp}</h2><p>This code will expire in 5 minutes.</p>";

        await _emailService.SendEmailAsync(email, subject, body);

        return Ok(new { Message = "OTP sent successfully", Otp = otp });
    }
}
