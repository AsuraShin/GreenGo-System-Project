using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenGoBackend.Models
{
    [Table("TopAttractions")]
    public class TopAttraction
    {
        [Key]
        public int AttractionId { get; set; }

        [Required]
        public int DestinationId { get; set; }

        public DateTime FeaturedDate { get; set; } = DateTime.Now;

        public string? ReasonForFeaturing { get; set; }

        // Foreign key
        [ForeignKey("DestinationId")]
        public virtual Destination? Destination { get; set; }
    }
}