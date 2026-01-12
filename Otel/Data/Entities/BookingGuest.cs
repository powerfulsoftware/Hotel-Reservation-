using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Otel.Data.Entities
{
    public class BookingGuest
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int GuestId { get; set; }
        // Bu misafir için toplam tutar (tüm konaklama süresi)
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; } = 0;

        public virtual Booking Booking { get; set; } = null!;
        public virtual Guest Guest { get; set; } = null!;
    }
}
