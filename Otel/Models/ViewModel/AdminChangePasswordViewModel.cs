using System.ComponentModel.DataAnnotations;

namespace Otel.Models.ViewModel
{
    public class AdminChangePasswordViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Yeni şifre zorunludur.")]
        public string? NewPassword { get; set; }

        [Required(ErrorMessage = "Yeni şifre tekrarı zorunludur.")]
        [Compare("NewPassword", ErrorMessage = "Yeni şifre ve tekrarı uyuşmuyor.")]
        public string? ConfirmPassword { get; set; }
    }
}
