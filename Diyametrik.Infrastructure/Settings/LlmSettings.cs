namespace Diyametrik.Infrastructure.Settings
{
    public sealed class LlmSettings
    {
        public string BaseUrl { get; init; } = null!;
        public string ApiKey { get; init; } = null!;
        public string[] Models { get; init; } = [];
        public int TimeoutSeconds { get; init; }
        public int MaxOutputTokens { get; init; }
    }
}
