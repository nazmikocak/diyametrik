namespace Hospital.Entities.DTOs.Auth
{
    public sealed record SignIn
    {
        // TODO: Data Annotations
        public string? Email { get; init; }

        public string? Password { get; init; }
    }
}