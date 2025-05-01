using Hospital.Entities.Enums;

namespace Hospital.Entities.DTOs.Patient
{
    public sealed record PatientInfo
    {
        public required int Id { get; init; }

        public required string CitizenshipNumber { get; init; }

        public required string FirstName { get; init; }

        public required string LastName { get; init; }

        public required Gender Gender { get; init; }

        public string FullName => $"{FirstName} {LastName}";
    }
}