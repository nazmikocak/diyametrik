using System.ComponentModel.DataAnnotations;

namespace Diyametrik.Entity.DTOs.Requests
{
    public record CreateMeasurementRequestDto
    {
        [Display(Name = "Ölçüm Tarihi")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Ölçüm tarihini seçin.")]
        public DateOnly? MeasuredOn { get; init; }

        [Display(Name = "Glikoz (mg/dL)")]
        [Range(40, 600, ErrorMessage = "Glikoz 40 ile 600 arasında olmalıdır.")]
        public int? Glucose { get; init; }

        [Display(Name = "Vücut Kitle İndeksi")]
        [Range(10.0, 80.0, ErrorMessage = "Vücut kitle indeksi 10 ile 80 arasında olmalıdır.")]
        public decimal? Bmi { get; init; }

        [Display(Name = "Tansiyon (mmHg)")]
        [Range(20, 200, ErrorMessage = "Tansiyon 20 ile 200 arasında olmalıdır.")]
        public int? BloodPressure { get; init; }

        [Display(Name = "Deri Kalınlığı (mm)")]
        [Range(5, 100, ErrorMessage = "Deri kalınlığı 5 ile 100 arasında olmalıdır.")]
        public int? SkinThickness { get; init; }

        [Display(Name = "İnsülin")]
        [Range(1, 1000, ErrorMessage = "İnsülin 1 ile 1000 arasında olmalıdır.")]
        public int? Insulin { get; init; }

        [Display(Name = "Gebelik Sayısı")]
        [Required(ErrorMessage = "Gebelik sayısını girin.")]
        [Range(0, 20, ErrorMessage = "Gebelik sayısı 0 ile 20 arasında olmalıdır.")]
        public int? Pregnancies { get; init; }

        [Display(Name = "Soygeçmiş")]
        [Required(ErrorMessage = "Soygeçmiş değerini girin.")]
        [Range(0.05, 3.0, ErrorMessage = "Soygeçmiş 0,05 ile 3 arasında olmalıdır.")]
        public decimal? Pedigree { get; init; }

        [Display(Name = "Diyabet tanısı var")]
        public bool HasDiabetes { get; init; }
    }
}
