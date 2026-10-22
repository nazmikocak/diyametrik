namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record VisitsByPageResponseDto
    {
        public required string Page { get; init; }
        public required int VisitCount { get; init; }
    }
}
