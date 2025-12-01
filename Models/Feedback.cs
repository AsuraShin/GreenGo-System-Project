using System.ComponentModel.DataAnnotations;

namespace GreenGoBackend.Models
{
    public class Feedback
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Optional: Status for Admin review (e.g., New, Reviewed)
        public string Status { get; set; } = "New";
    }
}