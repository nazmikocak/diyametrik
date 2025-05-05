namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record GeneralStatistics
    {
        public int TotalDiabetes { get; init; }

        public double AverageBMI { get; init; }

        public double AverageGlucose { get; init; }

        public double AveragePregnancies { get; init; }

        public double AverageBloodPressure { get; init; }

        public double AverageSkinThickness { get; init; }
    }
}