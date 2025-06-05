namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record RiskTarget
    {
        public double MinScore { get; init; }

        public double MaxScore { get; init; }

        public double AvgScore { get; init; }

        public string Category { get; set; } = string.Empty;
    }
}