namespace Diyametrik.Infrastructure.Settings
{
    public sealed class AuthSettings
    {
        public const string SectionName = "AuthSettings";

        public string InitialPassword { get; init; } = string.Empty;
    }
}
