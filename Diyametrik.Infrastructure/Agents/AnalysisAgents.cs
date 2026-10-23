using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Enums;
using Diyametrik.Infrastructure.Settings;
using Diyametrik.Infrastructure.Tools;
using Diyametrik.Infrastructure.Utilities;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace Diyametrik.Infrastructure.Agents
{
    public sealed class AnalysisAgents : IAnalysisAgents
    {
        private readonly LlmSettings _llmSettings;
        private readonly ChatTools _chatTools;


        public AnalysisAgents(IOptions<LlmSettings> llmSettings, ChatTools chatTools)
        {
            _llmSettings = llmSettings.Value;
            _chatTools = chatTools;
        }


        /// <inheritdoc />
        public AIAgent CreateChat(IChatClient chatClient, Action<ChatChartResponseDto> onChart)
        {
            return new ChatClientAgent(chatClient, new ChatClientAgentOptions
            {
                Name = AgentType.Chat.ToString(),
                ChatOptions = new ChatOptions
                {
                    Instructions = PromptBuilder.Build(AgentType.Chat),
                    MaxOutputTokens = _llmSettings.MaxOutputTokens,
                    Tools = _chatTools.Create(onChart)
                }
            });
        }


        /// <inheritdoc />
        public AIAgent CreateComment(IChatClient chatClient)
        {
            return new ChatClientAgent(chatClient, new ChatClientAgentOptions
            {
                Name = AgentType.Comment.ToString(),
                ChatOptions = new ChatOptions
                {
                    Instructions = PromptBuilder.Build(AgentType.Comment),
                    MaxOutputTokens = _llmSettings.MaxOutputTokens
                }
            });
        }
    }
}
