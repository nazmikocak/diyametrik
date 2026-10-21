namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record DashboardResponseDto
    {
        public required MeasurementSummaryResponseDto Summary { get; init; }
        public required IReadOnlyList<RiskDistributionResponseDto> RiskDistribution { get; init; }
        public required IReadOnlyList<GlucoseByAgeResponseDto> GlucoseByAge { get; init; }
        public required IReadOnlyList<GlucoseBmiPointResponseDto> GlucoseBmiPoints { get; init; }
        public required IReadOnlyList<FilterCountResponseDto> FilterCounts { get; init; }
    }
}
