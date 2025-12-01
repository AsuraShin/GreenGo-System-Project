using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenGoBackend.Models
{
    [Table("SiteAnalytics")]
    public class SiteAnalytics
    {
        [Key]
        public int LogId { get; set; }

        public int VisitorId { get; set; }

        [Required]
        [MaxLength(20)]
        public string VisitorType { get; set; }

        [MaxLength(255)]
        public string? PageVisited { get; set; }

        public DateTime VisitDate { get; set; } = DateTime.Now;

        [MaxLength(50)]
        public string? IpAddress { get; set; }

        [MaxLength(255)]
        public string? UserAgent { get; set; }
    }
}