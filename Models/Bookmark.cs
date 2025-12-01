using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenGoBackend.Models
{
    public class Bookmark
    {
        [Key]
        public int BookmarkId { get; set; }

        public int UserId { get; set; }

        public int DestinationId { get; set; }

        public string? Status { get; set; }

        public DateTime BookmarkedAt { get; set; } = DateTime.Now;

        [ForeignKey("DestinationId")]
        public Destination Destination { get; set; }
    }
}