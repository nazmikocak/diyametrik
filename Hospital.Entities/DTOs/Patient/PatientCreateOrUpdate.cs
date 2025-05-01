using Hospital.Entities.Enums;

namespace Hospital.Entities.DTOs.Patient
{
    public sealed record PatientCreateOrUpdate
    {
        // TODO: Data Annotations
        public string? CitizenshipNumber { get; init; }

        public string? FirstName { get; init; }

        public string? LastName { get; init; }

        public Gender? Gender { get; init; }
    }
}