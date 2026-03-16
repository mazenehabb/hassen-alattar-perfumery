// ملف: AuthDtos/LoginDto.cs
using System.ComponentModel.DataAnnotations;

namespace HassenAlAttarPerfumery.Shared.AuthDtos
{
    public class LoginDto
    {
        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        public string Password { get; set; } = string.Empty;
    }
}