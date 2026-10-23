using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record ChatMessageResponseDto
    {
        public required Guid Id { get; init; }
        public required string Question { get; init; }
        public string? Answer { get; init; }
        public ChatChartType? ChartType { get; init; }
        public required ChatMessageStatus Status { get; init; }
        public decimal? DurationSeconds { get; init; }
        public required DateTime CreatedAt { get; init; }
    }
}
