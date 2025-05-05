namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record BmiDistribution
    {
        public string BmiCategory { get; init; } = string.Empty;

        public int Total { get; init; }
    }
}