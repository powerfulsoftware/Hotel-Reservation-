using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Otel.Data.Entities
{
    //Misafir
    public class Guest
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [StringLength(50)]
        [Required(ErrorMessage = "Ad zorunludur")]
        public string? Adi { get; set; }
        [StringLength(50)]
        [Required(ErrorMessage = "Soyad zorunludur")]
        public string? Soyadi { get; set; }
        [StringLength(11)]
        [Required(ErrorMessage = "TC zorunludur")]
        public string? TC { get; set; }
        [StringLength(20)]
        public string? Telefon { get; set; } = null;

        public int Age { get; set; } = 0;

        public virtual ICollection<BookingGuest> BookingGuests { get; set; } = new List<BookingGuest>();
    }
}
