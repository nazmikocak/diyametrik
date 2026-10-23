namespace Diyametrik.Infrastructure.Settings
{
    public sealed class LlmSettings
    {
        public string BaseUrl { get; init; } = null!;
        public string ApiKey { get; init; } = null!;
        public string Model { get; init; } = null!;
        public int TimeoutSeconds { get; init; }
        public int MaxOutputTokens { get; init; }
    }
}
