namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record LlmChunkResponseDto
    {
        public string Text { get; init; } = string.Empty;
        public string? ToolName { get; init; }
        public ChatChartResponseDto? Chart { get; init; }
        public bool IsNewRound { get; init; }
        public bool IsFinal { get; init; }
    }
}
