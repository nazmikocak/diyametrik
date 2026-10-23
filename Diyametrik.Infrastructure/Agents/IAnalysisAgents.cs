using Diyametrik.Entity.DTOs.Responses;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Diyametrik.Infrastructure.Agents
{
    /// <summary>
    /// Builds the agents of the application. They do not know each other.
    /// </summary>
    public interface IAnalysisAgents
    {
        /// <summary>
        /// Builds the agent that answers questions about the data with its tools.
        /// </summary>
        /// <param name="onChart">Gets the chart of the answer; the last one counts.</param>
        AIAgent CreateChat(IChatClient chatClient, Action<ChatChartResponseDto> onChart);

        /// <summary>
        /// Builds the agent that comments on the data of one chart. It has no tools.
        /// </summary>
        AIAgent CreateComment(IChatClient chatClient);
    }
}
