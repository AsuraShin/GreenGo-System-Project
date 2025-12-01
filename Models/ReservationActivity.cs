using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenGoBackend.Models
{
    [Table("ReservationActivities")]
    public class ReservationActivity
    {
        [Key]
        public int Id { get; set; }

        public int ReservationId { get; set; }
        public int ActivityId { get; set; }

        // This stores how many people are doing this specific activity
        public int Quantity { get; set; } = 1;

        [ForeignKey("ReservationId")]
        public virtual Reservation? Reservation { get; set; }

        [ForeignKey("ActivityId")]
        public virtual Activity? Activity { get; set; }
    }
}