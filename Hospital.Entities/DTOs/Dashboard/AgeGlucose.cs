namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record AgeGlucose
    {
        public int Age { get; init; }
        public double AverageGlucose { get; init; }
    }
}