using Diyametrik.Entity.Models;

namespace Diyametrik.Repository.Abstract
{
    /// <summary>
    /// Stores the questions of the visitors and the answers of the agent.
    /// </summary>
    public interface IChatMessageRepository
    {
        /// <summary>
        /// Returns one page of the questions, the newest one first.
        /// </summary>
        Task<IReadOnlyList<ChatMessage>?> GetAllAsync(string? search, string? sort, string? direction, int offset, int limit, CancellationToken ct = default);

        /// <summary>
        /// Returns the number of questions that match the search.
        /// </summary>
        Task<int> GetCountAsync(string? search, CancellationToken ct = default);

        /// <summary>
        /// Returns the last answered questions of a chat, the oldest one first. Only the visitor who asked them gets them.
        /// </summary>
        Task<IReadOnlyList<ChatMessage>?> GetAllByConversationIdAsync(Guid conversationId, string visitorHash, int limit, CancellationToken ct = default);

        /// <summary>
        /// Returns a question with its answer.
        /// </summary>
        Task<ChatMessage?> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Saves a question.
        /// </summary>
        /// <remarks>
        /// Fails with <c>usp_insert_chat_message_daily_limit</c> when the visitor has asked <paramref name="dailyLimit" />
        /// questions since <paramref name="dayStart" />. Failed answers, and answers
        /// that a restart has left pending for five minutes, are not counted. Two questions sent together are counted one after the other.
        /// </remarks>
        Task<ChatMessage> CreateAsync(ChatMessage chatMessage, DateTime dayStart, int dailyLimit, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Writes the answer, the chart and the status of a question.
        /// </summary>
        Task<ChatMessage> UpdateAsync(ChatMessage chatMessage, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
