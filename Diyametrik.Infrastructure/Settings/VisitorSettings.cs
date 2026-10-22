namespace Diyametrik.Infrastructure.Settings
{
    public sealed class VisitorSettings
    {
        public const string SectionName = "VisitorSettings";

        public string HashKey { get; init; } = string.Empty;
    }
}
