using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenGoBackend.Models
{
    [Table("Availabilities")]
    public class Availability
    {
        [Key]
        public int AvailabilityId { get; set; }

        [Required]
        public int DestinationId { get; set; }

        [Required]
        public DateTime AvailableDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public int MaxCapacity { get; set; } = 100;

        public int CurrentBookings { get; set; } = 0;

        public int AvailableSlots { get; set; } = 100;

        public bool IsAvailable { get; set; } = true;

        [MaxLength(20)]
        public string? DayOfWeek { get; set; }

        public string? Notes { get; set; }

        // Foreign key
        [ForeignKey("DestinationId")]
        public virtual Destination? Destination { get; set; }
    }
}