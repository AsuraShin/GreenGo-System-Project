using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenGoBackend.Models
{
    [Table("Locations")]
    public class Location
    {
        [Key]
        public int LocationId { get; set; }

        [Required]
        [MaxLength(100)]
        public string CityName { get; set; }

        [MaxLength(50)]
        public string Region { get; set; } = "NCR";

        public string? Description { get; set; }

        // Navigation properties
        public virtual ICollection<Destination>? Destinations { get; set; }
    }
}