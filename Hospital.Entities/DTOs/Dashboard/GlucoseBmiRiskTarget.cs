namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record GlucoseBmiRiskTarget
    {
        public int Glucose { get; init; }

        public double BMI { get; init; }

        public double RiskScore { get; init; }

        public string RiskCategory { get; init; } = string.Empty;
    }
}