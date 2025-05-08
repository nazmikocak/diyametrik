namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record RiskPercentage
    {
        public double Percentage { get; set; }

        public string Category { get; set; } = string.Empty;
    }
}