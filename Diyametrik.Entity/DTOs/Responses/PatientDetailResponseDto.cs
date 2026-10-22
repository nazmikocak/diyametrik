namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record PatientDetailResponseDto
    {
        public required PatientResponseDto Patient { get; init; }
        public required int MeasurementCount { get; init; }
        public required RiskSimulationResponseDto Risk { get; init; }
        public required IReadOnlyList<PatientResponseDto> SimilarPatients { get; init; }
    }
}
