using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record ChatChartResponseDto
    {
        public required ChatChartType Type { get; init; }
        public ChartType? PanelChart { get; init; }
        public string? Title { get; init; }
        public string? LabelName { get; init; }
        public string? ValueName { get; init; }
        public string? Unit { get; init; }
        public decimal? DiabeticValue { get; init; }
        public bool IsPercent { get; init; }
        public List<ChatChartPointResponseDto> Points { get; init; } = [];
    }
}
