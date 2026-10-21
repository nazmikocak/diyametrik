namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record ComparisonGroupResponseDto
    {
        public required MeasurementSummaryResponseDto Summary { get; init; }
        public required IReadOnlyList<RiskDistributionResponseDto> RiskDistribution { get; init; }
        public required IReadOnlyList<GlucoseDistributionResponseDto> GlucoseDistribution { get; init; }
        public required IReadOnlyList<FilterCountResponseDto> FilterCounts { get; init; }
    }
}
