using System.ComponentModel.DataAnnotations;

public class GuestForBookingViewModel
{
    public int BookingId { get; set; }  

    public int? GuestId { get; set; }

    [Required(ErrorMessage = "TC zorunludur")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "TC 11 hane olmalıdır")]
    [RegularExpression("^[0-9]{11}$", ErrorMessage = "TC sadece 11 haneli rakam olmalıdır")]
    public string? TC { get; set; }

    [Required(ErrorMessage = "Ad zorunludur")]
    public string? Adi { get; set; }

    [Required(ErrorMessage = "Soyad zorunludur")]
    public string? Soyadi { get; set; }

    [StringLength(20)]
    public string? Telefon { get; set; }

    public int Age { get; set; }
}
