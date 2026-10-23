using Diyametrik.Entity.DTOs.Responses;

namespace Diyametrik.Infrastructure.Clients
{
    /// <summary>
    /// Runs the queries that the chat agent writes.
    /// </summary>
    public interface IQueryClient
    {
        /// <summary>
        /// Runs one query as the database user that reads only the views of the <c>ai</c> schema.
        /// </summary>
        /// <remarks>The query must have passed <c>QueryValidator</c>. It is stopped after 5 seconds.</remarks>
        /// <param name="rowLimit">The rows after this number are left out and the result is marked as truncated.</param>
        Task<QueryResultResponseDto> RunAsync(string query, int rowLimit, CancellationToken ct = default);
    }
}
