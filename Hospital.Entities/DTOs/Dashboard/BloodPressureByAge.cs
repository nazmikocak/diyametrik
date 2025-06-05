namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record BloodPressureByAge
    {
        public int AgeStart { get; init; }

        public double AvgBloodPressure { get; init; }
    }
}