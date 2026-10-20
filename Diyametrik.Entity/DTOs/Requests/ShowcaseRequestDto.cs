using System.ComponentModel.DataAnnotations;
using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.DTOs.Requests
{
    /// <summary>
    /// The sample form of the component page.
    /// </summary>
    public sealed record ShowcaseRequestDto
    {
        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(60, MinimumLength = 5, ErrorMessage = "Ad soyad 5 ile 60 karakter arasında olmalıdır.")]
        public string FullName { get; init; } = string.Empty;

        [Display(Name = "E-posta")]
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        public string Email { get; init; } = string.Empty;

        [Display(Name = "Glikoz")]
        [Range(40, 300, ErrorMessage = "Glikoz 40 ile 300 arasında olmalıdır.")]
        public int? Glucose { get; init; }

        [Display(Name = "Doğum Tarihi")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Doğum tarihini seçin.")]
        public DateOnly? BirthDate { get; init; }

        [Display(Name = "Şifre")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Şifre zorunludur.")]
        [RegularExpression(@"(?=.*\p{Lu})(?=.*\p{Ll})(?=.*\d).{8,64}", ErrorMessage = "Şifre aşağıdaki kurallara uymalıdır.")]
        public string Password { get; init; } = string.Empty;

        [Display(Name = "Risk")]
        [Required(ErrorMessage = "Risk grubunu seçin.")]
        public RiskLevel? RiskLevel { get; init; }

        [Display(Name = "Açıklama")]
        [StringLength(200, ErrorMessage = "Açıklama en fazla 200 karakter olabilir.")]
        public string? Description { get; init; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "Devam etmek için metni onaylayın.")]
        public bool IsAccepted { get; init; }
    }
}
