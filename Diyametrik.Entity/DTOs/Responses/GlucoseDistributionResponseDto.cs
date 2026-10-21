namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record GlucoseDistributionResponseDto
    {
        public required string GlucoseRange { get; init; }
        public required int PatientCount { get; init; }
        public decimal? PatientShare { get; init; }
    }
}
