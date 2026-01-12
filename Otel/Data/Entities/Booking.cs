using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Otel.Data.Entities
{
    //Rezervasyon
    public class Booking
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Lütfen bir oda seçiniz")]
        public int RoomId { get; set; }

        public virtual Room? Room { get; set; }
        [DataType(DataType.Date)]
        public DateTime StartDate {  get; set; }
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        // Bu rezervasyonun toplam fiyatı
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; } = 0;

        public bool IsCancelled { get; set; } = false;
        public bool IsCheckedIn { get; set; } = false;
        public bool IsCheckedOut { get; set; } = false;
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public virtual ICollection<BookingGuest> BookingGuests { get; set; } = new List<BookingGuest>();
    }
}
