namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record DashboardResponseDto
    {
        public required MeasurementSummaryResponseDto Summary { get; init; }
        public required List<RiskDistributionResponseDto> RiskDistribution { get; init; }
        public required List<GlucoseByAgeResponseDto> GlucoseByAge { get; init; }
        public required List<GlucoseBmiPointResponseDto> GlucoseBmiPoints { get; init; }
        public required List<FilterCountResponseDto> FilterCounts { get; init; }
    }
}
