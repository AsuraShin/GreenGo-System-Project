using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;

namespace GreenGoBackend.Models
{
    [Table("Reservations")]
    public class Reservation
    {
        [Key]
        public int ReservationId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int DestinationId { get; set; }

        public int? ActivityId { get; set; }

        [Required]
        public DateTime ReservationDate { get; set; }

        public TimeSpan? ReservationTime { get; set; }

        [Required]
        public int NumberOfParticipants { get; set; } = 1;

        [MaxLength(100)]
        public string? QrCode { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "pending"; // pending, confirmed, cancelled, completed

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Foreign keys
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("DestinationId")]
        public virtual Destination? Destination { get; set; }

        [ForeignKey("ActivityId")]
        public virtual Activity? Activity { get; set; }

        public virtual ICollection<ReservationActivity> ReservationActivities { get; set; } = new List<ReservationActivity>();
        // Navigation properties
        public virtual Transaction? Transaction { get; set; }

        [MaxLength(6)]
        public string? VerificationCode { get; set; } // Stores the OTP

        public DateTime? VerificationCodeExpiry { get; set; } // Validity check
    }
}