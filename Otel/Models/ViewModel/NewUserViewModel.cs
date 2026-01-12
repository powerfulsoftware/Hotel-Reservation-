using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Otel.Models.ViewModel
{
    public class NewUserViewModel
    {
        public int UserId { get; set; }

        [DisplayName("TC"), StringLength(11, ErrorMessage = "{0} alanı max. {1} karakter olmalıdır.")]
        public string? TC { get; set; }

        [DisplayName("Adı"), StringLength(50, ErrorMessage = "{0} alanı max. {1} karakter olmalıdır.")]
        public string? Adi { get; set; }

        [DisplayName("Soyadı"), StringLength(50, ErrorMessage = "{0} alanı max. {1} karakter olmalıdır.")]
        public string? Soyadi { get; set; }

        [DisplayName("Email"), StringLength(50, ErrorMessage = "{0} alanı max. {1} karakter olmalıdır.")]
        public string? Email { get; set; }

        [DisplayName("UserName"), StringLength(50, ErrorMessage = "{0} alanı max. {1} karakter olmalıdır.")]
        public string? UserName { get; set; }

        [DisplayName("Şifre"), StringLength(50, ErrorMessage = "{0} alanı max. {1} karakter olmalıdır.")]
        public string? Sifre { get; set; }

        public List<string>? roller {  get; set; }
    }



}
