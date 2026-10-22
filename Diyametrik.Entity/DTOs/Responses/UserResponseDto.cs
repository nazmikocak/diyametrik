using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record UserResponseDto
    {
        public required Guid Id { get; init; }
        public required UserRole Role { get; init; }
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public required string Email { get; init; }
        public DateTime? LastLoginAt { get; init; }
    }
}
