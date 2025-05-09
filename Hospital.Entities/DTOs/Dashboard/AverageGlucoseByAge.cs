namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record AverageGlucoseByAge
    {
        public int Age { get; init; }
        public double AverageGlucose { get; init; }
    }
}