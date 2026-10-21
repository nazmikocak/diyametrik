namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record ComparisonResponseDto
    {
        public required ComparisonGroupResponseDto First { get; init; }
        public required ComparisonGroupResponseDto Second { get; init; }
    }
}
