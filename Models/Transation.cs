using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenGoBackend.Models
{
    [Table("Transactions")]
    public class Transaction
    {
        [Key]
        public int TransactionId { get; set; }

        [Required]
        public int UserId { get; set; }

        public int? ReservationId { get; set; }

        [Required]
        public int DestinationId { get; set; }

        [Required]
        public int PaymentMethodId { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "pending"; // pending, completed, failed, refunded

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        // Foreign keys
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("ReservationId")]
        public virtual Reservation? Reservation { get; set; }

        [ForeignKey("DestinationId")]
        public virtual Destination? Destination { get; set; }

        [ForeignKey("PaymentMethodId")]
        public virtual PaymentMethod? PaymentMethod { get; set; }

        // Navigation properties
        public virtual Receipt? Receipt { get; set; }
    }
}