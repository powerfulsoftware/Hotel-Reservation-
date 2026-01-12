using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Otel.Data.Entities
{
    // Oda
    public class Room
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string? OdaNumarasi { get; set; }
        public int RoomTypeId { get; set; }
        public virtual RoomType? RoomType { get; set; }

        public virtual ICollection<RoomPricing>? RoomPricings { get; set; }

        public virtual ICollection<Booking>? Bookings { get; set; }

        public RoomStatus Status { get; set; } = RoomStatus.Available;

        [NotMapped]
        public string Tum
        {
            get
            {
                return OdaNumarasi + " ( " + RoomType!.Adi + " )";
            }
        }
    }
}
