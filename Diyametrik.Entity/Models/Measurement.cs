using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.Models
{
    public sealed class Measurement : BaseEntity
    {
        public required Guid PatientId { get; set; }
        public required DateOnly MeasuredOn { get; set; }
        public int? Age { get; set; }
        public required int Pregnancies { get; set; }
        public int? Glucose { get; set; }
        public int? BloodPressure { get; set; }
        public int? SkinThickness { get; set; }
        public int? Insulin { get; set; }
        public decimal? Bmi { get; set; }
        public required decimal Pedigree { get; set; }
        public required bool HasDiabetes { get; set; }
        public decimal? RiskScore { get; set; }
        public RiskLevel? RiskLevel { get; set; }
        public PregnancyGroup? PregnancyGroup { get; set; }
        public GlucoseGroup? GlucoseGroup { get; set; }
        public BmiGroup? BmiGroup { get; set; }
    }
}
