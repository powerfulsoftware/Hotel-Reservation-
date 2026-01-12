using Microsoft.AspNetCore.Identity;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Otel.Data.Entities
{
    public class AppUser :IdentityUser<int>
    {
        [DisplayName("TC"), StringLength(11, ErrorMessage = "{0} alanı max. {1} karakter olmalıdır.")]
        public string? TC { get; set; }

        [DisplayName("Adı"), StringLength(50, ErrorMessage = "{0} alanı max. {1} karakter olmalıdır.")]
        public string? Adi { get; set; }

        [DisplayName("Soyadı"), StringLength(50, ErrorMessage = "{0} alanı max. {1} karakter olmalıdır.")]
        public string? Soyadi { get; set; }

        [DisplayName("Atiflik Durumu")]
        public bool IsActive { get; set; }
    }
}
