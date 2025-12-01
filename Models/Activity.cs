using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenGoBackend.Models
{
    [Table("Activities")]
    public class Activity
    {
        [Key]
        public int ActivityId { get; set; }

        [Required]
        public int DestinationId { get; set; }

        [Required]
        [MaxLength(200)]
        public string ActivityName { get; set; } // This was 'Name' in the seeder

        public string? Description { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal Fee { get; set; } = 0; // This was 'Price' in the seeder

        // === NEW FIELD ===
        [MaxLength(500)]
        public string? ImageUrl { get; set; } 

        // --- Other fields ---
        public bool IsFree { get; set; } = true;
        public int DurationMinutes { get; set; }
        public int MaxParticipants { get; set; }
        public bool RequiresReservation { get; set; } = false;
        [MaxLength(50)]
        public string? DifficultyLevel { get; set; }
        public string? Requirements { get; set; }
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("DestinationId")]
        public virtual Destination? Destination { get; set; }
        public virtual ICollection<Reservation>? Reservations { get; set; }
    }
}