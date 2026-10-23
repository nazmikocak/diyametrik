namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record ChatChartPointResponseDto
    {
        public string? Label { get; init; }
        public string? Group { get; init; }
        public decimal? X { get; init; }
        public decimal? Value { get; init; }
    }
}
