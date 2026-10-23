using System.ComponentModel.DataAnnotations;
using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.DTOs.Requests
{
    public sealed record ChartCommentRequestDto
    {
        [Required(ErrorMessage = "Grafik seçilmedi.")]
        [EnumDataType(typeof(ChartType), ErrorMessage = "Grafik geçerli değil.")]
        public ChartType? ChartType { get; init; }

        public Guid? PatientId { get; init; }
        public MeasurementFilterRequestDto First { get; init; } = new();
        public MeasurementFilterRequestDto Second { get; init; } = new();
    }
}
