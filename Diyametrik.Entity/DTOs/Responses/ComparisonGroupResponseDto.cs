namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record ComparisonGroupResponseDto
    {
        public required MeasurementSummaryResponseDto Summary { get; init; }
        public required List<RiskDistributionResponseDto> RiskDistribution { get; init; }
        public required List<GlucoseDistributionResponseDto> GlucoseDistribution { get; init; }
        public required List<FilterCountResponseDto> FilterCounts { get; init; }
    }
}
