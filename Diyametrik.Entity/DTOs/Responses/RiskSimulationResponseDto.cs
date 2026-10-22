using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record RiskSimulationResponseDto
    {
        public required decimal Glucose { get; init; }
        public required decimal Bmi { get; init; }
        public required int Age { get; init; }
        public required decimal RiskScore { get; init; }
        public required RiskLevel RiskLevel { get; init; }
        public required decimal GlucoseEffect { get; init; }
        public required decimal BmiEffect { get; init; }
        public required decimal AgeEffect { get; init; }
        public required decimal PregnanciesEffect { get; init; }
        public required decimal PedigreeEffect { get; init; }
    }
}
