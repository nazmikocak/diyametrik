namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record ManagementResponseDto
    {
        public required VisitSummaryResponseDto Summary { get; init; }
        public required IReadOnlyList<VisitorsByDayResponseDto> VisitorsByDay { get; init; }
        public required IReadOnlyList<VisitsByPageResponseDto> VisitsByPage { get; init; }
    }
}
