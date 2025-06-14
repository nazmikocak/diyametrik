namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record Dashboard
    {
        public required GeneralStatistics GeneralStatistics { get; init; }

        public required IEnumerable<RiskSegmentation> RiskSegmentation { get; init; }
        
        public required IEnumerable<AvgGlucoseByAge> AverageGlucoseByAge { get; init; }

        public required IEnumerable<BmiDistribution> BmiDistribution { get; init; }

        public required RiskTarget RiskTarget { get; init; }

        public required IEnumerable<BloodPressureByAgeAndBmi> BloodPressureByAgeAndBmi { get; init; }

        public required IEnumerable<BloodPressureByAge> BloodPressureByAge { get; init; }

        public required IEnumerable<GlucoseBmiRiskTarget> GlucoseBmiRiskTarget { get; init; }

        public required PregnancyRange PregnancyRange { get; init; }
    }
}