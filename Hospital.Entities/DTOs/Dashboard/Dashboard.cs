namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record Dashboard
    {
        public required GeneralStatistics GeneralStatistics { get; init; }

        public required IEnumerable<RiskSegmentation> RiskSegmentation { get; init; }
        
        public required IEnumerable<AverageGlucoseByAge> AverageGlucoseByAge { get; init; }

        public required IEnumerable<BmiDistribution> BmiDistribution { get; init; }

        public required RiskPercentage RiskPercentage { get; init; }

        public required IEnumerable<BloodPressureByAgeAndBmi> BloodPressureByAgeAndBmi { get; init; }

        public required IEnumerable<BloodPressureByAge> BloodPressureByAge { get; init; }
    }
}