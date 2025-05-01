using Hospital.Entities.Enums;

namespace Hospital.Entities.Models
{
    public sealed class Doctor : EntityBase
    {
        public required string FirstName { get; set; }

        public required string LastName { get; set; }

        public required string Specialty { get; set; } = "İç Hastalıkları";

        public required Gender Gender { get; set; }

        public required DoctorTitle Title { get; set; }

        public required string Email { get; set; }

        public required string PasswordHash { get; set; }
    }
}