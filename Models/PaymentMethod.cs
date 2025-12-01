using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenGoBackend.Models
{
    [Table("PaymentMethods")]
    public class PaymentMethod
    {
        [Key]
        public int PaymentMethodId { get; set; }

        [Required]
        [MaxLength(50)]
        public string MethodName { get; set; }

        public bool IsActive { get; set; } = true;

        public string? Description { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal ProcessingFee { get; set; } = 0;

        // Navigation properties
        public virtual ICollection<Transaction>? Transactions { get; set; }
    }
}