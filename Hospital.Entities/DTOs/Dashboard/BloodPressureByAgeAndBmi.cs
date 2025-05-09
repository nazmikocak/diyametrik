namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record BloodPressureByAgeAndBmi
    {
        public string AgeCategory { get; init; } = string.Empty;
        public string BMICategory { get; init; } = string.Empty;
        public double AverageBloodPressure { get; init; }
    }
}