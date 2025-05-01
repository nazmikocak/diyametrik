using Hospital.Entities.Enums;

namespace Hospital.Entities.DTOs.Auth
{
    public sealed record SignUp
    {
        // TODO: Data Annotations
        public string? FirstName { get; init; }

        public string? LastName { get; init; }

        public Gender Gender { get; init; }

        public DoctorTitle Title { get; init; }

        public string? Email { get; init; }

        public string? Password { get; init; }

        public string? ConfirmPassword { get; init; }
    }
}