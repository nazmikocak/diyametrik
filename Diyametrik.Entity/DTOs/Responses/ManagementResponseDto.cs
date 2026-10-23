namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record ManagementResponseDto
    {
        public required VisitSummaryResponseDto Summary { get; init; }
        public required List<VisitorsByDayResponseDto> VisitorsByDay { get; init; }
        public required List<VisitsByPageResponseDto> VisitsByPage { get; init; }
    }
}
