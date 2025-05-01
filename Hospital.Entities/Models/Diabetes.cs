namespace Hospital.Entities.Models
{
    public sealed class Diabetes : EntityBase
    {
        public required DateTime DateOfBirth { get; set; }

        public required int Pregnancies { get; set; }

        public required int Glucose { get; set; }

        public required int BloodPressure { get; set; }

        public required int Insulin { get; set; }

        public required double BMI { get; set; }

        public required double DiabetesPedigreeFunction { get; set; }

        public required int PatientId { get; set; }

        // Navigation Property (Dapper ile manuel doldurulabilir veya JOIN ile çekilebilir)
        // public Patient? Patient { get; set; }
    }
}