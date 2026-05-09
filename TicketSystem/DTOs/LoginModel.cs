// DTOs/LoginModel.cs

using System.ComponentModel.DataAnnotations;

namespace TicketSystem.Models.Dto
{
    // Login işlemleri için kullanılan veri modeli
    public class LoginModel
    {
        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre alanı zorunludur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
