namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record RiskSegmentation
    {
        public string Segment { get; init; } = string.Empty;

        public int Total { get; init; }
    }
}