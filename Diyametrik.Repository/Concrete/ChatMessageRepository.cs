using System.Data;
using Dapper;
using Diyametrik.Entity.Models;
using Diyametrik.Repository.Abstract;

namespace Diyametrik.Repository.Concrete
{
    public sealed class ChatMessageRepository : IChatMessageRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public ChatMessageRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<ChatMessage>?> GetAllAsync(string? search, string? sort, string? direction, int offset, int limit, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            var rows = await connection.QueryAsync<ChatMessage>(new CommandDefinition(
                "usp_get_all_chat_messages",
                new
                {
                    p_search = search,
                    p_sort = sort,
                    p_direction = direction,
                    p_offset = offset,
                    p_limit = limit
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
            var items = rows.AsList();

            return items.Count > 0 ? items : null;
        }


        /// <inheritdoc />
        public async Task<int> GetCountAsync(string? search, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            return await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "usp_get_chat_message_count",
                new { p_search = search },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<ChatMessage>?> GetAllByConversationIdAsync(Guid conversationId, string visitorHash, int limit, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            var rows = await connection.QueryAsync<ChatMessage>(new CommandDefinition(
                "usp_get_all_chat_messages_by_conversation_id",
                new
                {
                    p_conversation_id = conversationId,
                    p_visitor_hash = visitorHash,
                    p_limit = limit
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
            var items = rows.AsList();

            return items.Count > 0 ? items : null;
        }


        /// <inheritdoc />
        public async Task<ChatMessage?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            return await connection.QuerySingleOrDefaultAsync<ChatMessage>(new CommandDefinition(
                "usp_get_chat_message_by_id",
                new { p_id = id },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<ChatMessage> CreateAsync(ChatMessage chatMessage, DateTime dayStart, int dailyLimit, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            return await unitOfWork.Connection.QuerySingleAsync<ChatMessage>(new CommandDefinition(
                "usp_insert_chat_message",
                new
                {
                    p_id = chatMessage.Id,
                    p_visitor_hash = chatMessage.VisitorHash,
                    p_conversation_id = chatMessage.ConversationId,
                    p_question = chatMessage.Question,
                    p_status = chatMessage.Status.ToString(),
                    p_day_start = dayStart,
                    p_daily_limit = dailyLimit
                },
                transaction: unitOfWork.Transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<ChatMessage> UpdateAsync(ChatMessage chatMessage, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            return await unitOfWork.Connection.QuerySingleAsync<ChatMessage>(new CommandDefinition(
                "usp_update_chat_message",
                new
                {
                    p_id = chatMessage.Id,
                    p_answer = chatMessage.Answer,
                    p_chart = chatMessage.Chart,
                    p_status = chatMessage.Status.ToString()
                },
                transaction: unitOfWork.Transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }
    }
}
