using System;

namespace GreenGoBackend.Models
{
    public class UserProfileDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Title { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Country { get; set; }

        public string? ProfilePictureUrl { get; set; }
    }
}
