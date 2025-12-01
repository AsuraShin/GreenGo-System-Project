using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenGoBackend.Models
{
    [Table("Receipts")]
    public class Receipt
    {
        [Key]
        public int ReceiptId { get; set; }

        [Required]
        public int TransactionId { get; set; }

        [Required]
        [MaxLength(50)]
        public string ReceiptNumber { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal Subtotal { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal Tax { get; set; } = 0;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal ProcessingFee { get; set; } = 0;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalAmount { get; set; }

        [MaxLength(50)]
        public string? PaymentMethod { get; set; }

        [Required]
        [MaxLength(20)]
        public string PaymentStatus { get; set; } = "paid"; // paid, refunded

        public string? Notes { get; set; }

        public DateTime IssuedAt { get; set; } = DateTime.Now;

        // Foreign key
        [ForeignKey("TransactionId")]
        public virtual Transaction? Transaction { get; set; }
    }
}