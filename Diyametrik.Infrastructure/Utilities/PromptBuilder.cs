using Diyametrik.Entity.Enums;

namespace Diyametrik.Infrastructure.Utilities
{
    public static class PromptBuilder
    {
        private static readonly string PromptsRoot = Path.Combine(AppContext.BaseDirectory, "Prompts");
        private static readonly Dictionary<AgentType, string> Prompts = Enum.GetValues<AgentType>().ToDictionary(
            agentType => agentType,
            agentType => File.ReadAllText(Path.Combine(PromptsRoot, $"{agentType.ToString().ToLowerInvariant()}.md")));


        /// <summary>
        /// Returns the instructions of an agent.
        /// </summary>
        /// <remarks>The files are read from disk once and cached.</remarks>
        public static string Build(AgentType agentType)
        {
            return Prompts[agentType];
        }
    }
}
