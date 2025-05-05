namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record RiskSegmentation
    {
        public string RiskSegment { get; init; } = string.Empty;

        public int Total { get; init; }
    }
}