using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenGoBackend.Models
{
    [Table("Reviews")]
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int DestinationId { get; set; }
        public int ReservationId { get; set; }
        
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        public string? ReviewText { get; set; }

        public DateTime? VisitDate { get; set; }

        public int HelpfulCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relations
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("DestinationId")]
        public virtual Destination? Destination { get; set; }

        // Navigation Property
        [ForeignKey("ReservationId")]
        public virtual Reservation? Reservation { get; set; }
    }
}