using Hospital.Entities.Enums;

namespace Hospital.Entities.Models
{
    public sealed class Patient : EntityBase
    {
        public required string CitizenshipNumber { get; set; }

        public required string FirstName { get; set; }

        public required string LastName { get; set; }

        public required Gender Gender { get; set; }
    }
}