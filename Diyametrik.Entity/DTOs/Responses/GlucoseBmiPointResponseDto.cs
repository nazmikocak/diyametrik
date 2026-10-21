using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record GlucoseBmiPointResponseDto
    {
        public required Guid PatientId { get; init; }
        public required int Glucose { get; init; }
        public required decimal Bmi { get; init; }
        public required RiskLevel RiskLevel { get; init; }
    }
}
