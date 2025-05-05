namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record AgeBloodPressure
    {
        public int AgeStart { get; init; }

        public double AverageBloodPressure { get; init; }
    }
}