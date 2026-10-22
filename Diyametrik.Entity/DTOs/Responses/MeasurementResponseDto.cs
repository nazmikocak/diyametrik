using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record MeasurementResponseDto
    {
        public required Guid Id { get; init; }
        public required DateOnly MeasuredOn { get; init; }
        public required int Age { get; init; }
        public required int Pregnancies { get; init; }
        public int? Glucose { get; init; }
        public int? BloodPressure { get; init; }
        public int? SkinThickness { get; init; }
        public int? Insulin { get; init; }
        public decimal? Bmi { get; init; }
        public required decimal Pedigree { get; init; }
        public required bool HasDiabetes { get; init; }
        public required decimal RiskScore { get; init; }
        public required RiskLevel RiskLevel { get; init; }
    }
}
