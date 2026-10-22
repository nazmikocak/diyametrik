namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record VisitSummaryResponseDto
    {
        public required int TodayVisitorCount { get; init; }
        public required int YesterdayVisitorCount { get; init; }
        public required int TodayVisitCount { get; init; }
        public required int YesterdayVisitCount { get; init; }
        public required int TodayPatientVisitCount { get; init; }
        public required int YesterdayPatientVisitCount { get; init; }
        public required int TodayQuestionCount { get; init; }
        public required int YesterdayQuestionCount { get; init; }
    }
}
