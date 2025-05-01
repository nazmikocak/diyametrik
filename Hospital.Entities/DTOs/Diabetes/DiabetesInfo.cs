using Hospital.Entities.DTOs.Patient;

namespace Hospital.Entities.DTOs.Diabetes
{
    public sealed record DiabetesInfo
    {
        public int Id { get; init; }

        public required DateTime DateOfBirth { get; init; }

        public required int Pregnancies { get; init; }

        public required int Glucose { get; init; }

        public required int BloodPressure { get; init; }

        public required int Insulin { get; init; }

        public required double BMI { get; init; }

        public required double DiabetesPedigreeFunction { get; init; }

        public DateTime UpdatedDate { get; init; }

        public DateTime CreatedDate { get; init; }

        public required PatientInfo Patient { get; init; }
    }
}