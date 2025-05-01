using Hospital.Entities.DTOs.Patient;

namespace Hospital.Entities.DTOs.Diabetes
{
    public sealed record DiabetesCreateOrUpdate
    {
        public required DateTime DateOfBirth { get; init; }

        public required int Pregnancies { get; init; }

        public required int Glucose { get; init; }

        public required int BloodPressure { get; init; }

        public required int Insulin { get; init; }

        public required double BMI { get; init; }

        public required double DiabetesPedigreeFunction { get; init; }

        public required int PatientId { get; init; }
    }
}