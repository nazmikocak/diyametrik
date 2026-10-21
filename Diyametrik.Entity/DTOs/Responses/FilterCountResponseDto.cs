namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record FilterCountResponseDto
    {
        public required string FilterName { get; init; }
        public required string FilterValue { get; init; }
        public required int PatientCount { get; init; }
    }
}
