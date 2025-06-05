namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record AvgGlucoseByAge
    {
        public int Age { get; init; }
        public double AvgGlucose { get; init; }
    }
}