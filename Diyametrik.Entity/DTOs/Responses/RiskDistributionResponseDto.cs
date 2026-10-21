using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record RiskDistributionResponseDto
    {
        public required RiskLevel RiskLevel { get; init; }
        public required int PatientCount { get; init; }
        public decimal? PatientShare { get; init; }
    }
}
