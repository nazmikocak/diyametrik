namespace Diyametrik.Infrastructure.Settings
{
    public sealed class AdminSettings
    {
        public const string SectionName = "AdminSettings";

        public string Email { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
    }
}
