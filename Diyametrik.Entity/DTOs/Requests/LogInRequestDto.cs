using System.ComponentModel.DataAnnotations;

namespace Diyametrik.Entity.DTOs.Requests
{
    public sealed record LogInRequestDto
    {
        [Display(Name = "E-posta")]
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "E-posta adresinizi girin.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StringLength(254, ErrorMessage = "E-posta adresi en fazla 254 karakter olabilir.")]
        public string Email { get; init; } = string.Empty;

        [Display(Name = "Şifre")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Şifrenizi girin.")]
        [StringLength(64, ErrorMessage = "Şifre en fazla 64 karakter olabilir.")]
        public string Password { get; init; } = string.Empty;

        public string? ReturnUrl { get; init; }
    }
}
