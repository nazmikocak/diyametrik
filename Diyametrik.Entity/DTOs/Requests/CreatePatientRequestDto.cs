using System.ComponentModel.DataAnnotations;

namespace Diyametrik.Entity.DTOs.Requests
{
    public record CreatePatientRequestDto : CreateMeasurementRequestDto
    {
        [Display(Name = "Ad")]
        [Required(ErrorMessage = "Adı girin.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        public string FirstName { get; init; } = string.Empty;

        [Display(Name = "Soyad")]
        [Required(ErrorMessage = "Soyadı girin.")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        public string LastName { get; init; } = string.Empty;

        [Display(Name = "Doğum Tarihi")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Doğum tarihini seçin.")]
        public DateOnly? BirthDate { get; init; }
    }
}
