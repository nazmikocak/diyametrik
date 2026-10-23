using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Service.Utilities;

namespace Diyametrik.Service.Abstract
{
    /// <summary>
    /// Answers the questions of the visitors with the chat agent.
    /// </summary>
    public interface IChatMessageService
    {
        /// <summary>
        /// Returns one page of the questions for the managers.
        /// </summary>
        Task<PaginationResponseDto<ChatMessageResponseDto>> GetAllAsync(ChatMessageFilterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns the chart of an answer that a visitor has added to the panel.
        /// </summary>
        Task<ChatChartResponseDto> GetChartAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Saves a question and returns the producer of its answer.
        /// </summary>
        /// <remarks>
        /// A question that is over the daily limit is refused here, before the stream starts. The answer is saved even
        /// when the visitor leaves; a failed one does not count for the limit.
        /// </remarks>
        Task<EventProducer> CreateAsync(string visitorHash, CreateChatMessageRequestDto request, CancellationToken ct = default);
    }
}
