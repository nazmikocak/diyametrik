using System.ComponentModel.DataAnnotations;

namespace Diyametrik.Entity.DTOs.Requests
{
    public sealed record CreateUserRequestDto
    {
        [Display(Name = "Ad")]
        [Required(ErrorMessage = "Adı girin.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        public string FirstName { get; init; } = string.Empty;

        [Display(Name = "Soyad")]
        [Required(ErrorMessage = "Soyadı girin.")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        public string LastName { get; init; } = string.Empty;

        [Display(Name = "E-posta")]
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "E-posta adresini girin.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StringLength(254, ErrorMessage = "E-posta adresi en fazla 254 karakter olabilir.")]
        public string Email { get; init; } = string.Empty;

        [Display(Name = "Şifre")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Şifreyi girin.")]
        [RegularExpression(@"(?=.*\p{Lu})(?=.*\p{Ll})(?=.*\d).{8,64}", ErrorMessage = "Şifre aşağıdaki kurallara uymalıdır.")]
        public string Password { get; init; } = string.Empty;
    }
}
