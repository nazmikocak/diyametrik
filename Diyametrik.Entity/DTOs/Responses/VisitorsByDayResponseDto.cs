namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record VisitorsByDayResponseDto
    {
        public required DateOnly Day { get; init; }
        public required int VisitorCount { get; init; }
        public required int VisitCount { get; init; }
    }
}
