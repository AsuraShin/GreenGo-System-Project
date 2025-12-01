using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenGoBackend.Models
{
    [Table("Tips")]
    public class Tip
    {
        [Key]
        public int TipId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        [MaxLength(50)]
        public string? Category { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}