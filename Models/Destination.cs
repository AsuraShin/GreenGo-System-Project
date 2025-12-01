using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenGoBackend.Models
{
    [Table("Destinations")]
    public class Destination
    {
        [Key]
        public int DestinationId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int LocationId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        public string? Description { get; set; }

        [MaxLength(255)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [Column(TypeName = "decimal(10, 7)")]
        public decimal? Latitude { get; set; }

        [Column(TypeName = "decimal(10, 7)")]
        public decimal? Longitude { get; set; }

        [Column(TypeName = "decimal(3, 2)")]
        public decimal? SustainabilityRating { get; set; }

        public bool RequiresReservation { get; set; } = false;

        public bool RequiresPayment { get; set; } = false;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? EntranceFee { get; set; } = 0;

        [MaxLength(500)]
        public string? Photos { get; set; }

        
        public string? GalleryImages { get; set; }

        [Column(TypeName = "decimal(3, 2)")]
        public decimal AverageRating { get; set; } = 0;

        public int TotalReviews { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        
        [MaxLength(500)]
        public string? GoogleMapsEmbedUrl { get; set; }

        [MaxLength(50)]
        public string? PriceLabel { get; set; }

        [MaxLength(100)]
        public string? HoursDaily { get; set; }

        [MaxLength(255)]
        public string? HoursNotice { get; set; }

        [MaxLength(50)]
        public string? ContactPhone { get; set; }

        [MaxLength(100)]
        public string? ContactEmail { get; set; }

        
        public string? Highlights { get; set; }
        public string? IncludedServices { get; set; }

        // === Foreign keys ===
        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }

        [ForeignKey("LocationId")]
        public virtual Location? Location { get; set; }

        // === Navigation properties ===
        public virtual ICollection<Bookmark>? Bookmarks { get; set; }
        public virtual ICollection<Reservation>? Reservations { get; set; }
        public virtual ICollection<Review>? Reviews { get; set; }
        public virtual ICollection<Activity>? Activities { get; set; }
        public virtual ICollection<Availability>? Availabilities { get; set; }
        public virtual TopAttraction? TopAttraction { get; set; }
    }
}