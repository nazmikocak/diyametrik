using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record MeasurementSummaryResponseDto
    {
        public required int PatientCount { get; init; }
        public required int DiabeticCount { get; init; }
        public decimal? DiabeticShare { get; init; }
        public decimal? AverageRisk { get; init; }
        public RiskLevel? AverageRiskLevel { get; init; }
        public decimal? AveragePregnancies { get; init; }
        public decimal? AverageGlucose { get; init; }
        public required decimal OverallAverageGlucose { get; init; }
        public required decimal DiabeticAverageGlucose { get; init; }
        public decimal? AverageBmi { get; init; }
        public required decimal OverallAverageBmi { get; init; }
        public required decimal DiabeticAverageBmi { get; init; }
        public decimal? AverageBloodPressure { get; init; }
        public required decimal OverallAverageBloodPressure { get; init; }
        public required decimal DiabeticAverageBloodPressure { get; init; }
    }
}
