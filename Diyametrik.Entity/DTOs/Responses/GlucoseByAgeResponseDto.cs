using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record GlucoseByAgeResponseDto
    {
        public required string AgeRange { get; init; }
        public required AgeGroup AgeGroup { get; init; }
        public decimal? AverageGlucose { get; init; }
        public decimal? OverallAverageGlucose { get; init; }
        public required int PatientCount { get; init; }
    }
}
