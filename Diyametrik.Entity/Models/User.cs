using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.Models
{
    public sealed class User : BaseEntity
    {
        public required UserRole Role { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public string? PasswordHash { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }
}
