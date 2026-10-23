using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Models;

namespace Diyametrik.Infrastructure.Clients
{
    /// <summary>
    /// The only connection to the language model.
    /// </summary>
    public interface ILlmClient
    {
        /// <summary>
        /// Asks the chat agent and returns its answer in pieces: text, started tools and the chart.
        /// </summary>
        /// <remarks>Any failure of the model or its time limit comes as an exception while the pieces are read.</remarks>
        /// <param name="history">The earlier questions with their answers, the oldest one first.</param>
        IAsyncEnumerable<LlmChunkResponseDto> StreamAnswerAsync(IReadOnlyList<ChatMessage> history, string question, CancellationToken ct = default);

        /// <summary>
        /// Asks the comment agent for a few sentences about a chart.
        /// </summary>
        /// <param name="data">The data of the chart as JSON.</param>
        Task<string> CommentAsync(string chartName, string data, CancellationToken ct = default);
    }
}
