using Diyametrik.Entity.DTOs.Responses;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Diyametrik.Infrastructure.Clients
{
    public sealed class QueryClient : IQueryClient
    {
        private const int TimeoutSeconds = 5;

        private readonly string _connectionString;


        public QueryClient(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DatabaseConnection")
                ?? throw new InvalidOperationException("The DatabaseConnection connection string is missing.");

            _connectionString = new SqlConnectionStringBuilder(connectionString) { Pooling = false }.ConnectionString;
        }


        /// <inheritdoc />
        public async Task<QueryResultResponseDto> RunAsync(string query, int rowLimit, CancellationToken ct = default)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(ct);

            await using (var userCommand = new SqlCommand("SET TEXTSIZE 4000; EXECUTE AS USER = N'ai_reader' WITH NO REVERT;", connection))
            {
                await userCommand.ExecuteNonQueryAsync(ct);
            }

            await using var command = new SqlCommand(query, connection) { CommandTimeout = TimeoutSeconds };
            await using var reader = await command.ExecuteReaderAsync(ct);

            List<string> columns = [.. Enumerable.Range(0, reader.FieldCount).Select(reader.GetName)];
            List<IReadOnlyList<object?>> rows = [];
            var isTruncated = false;

            while (await reader.ReadAsync(ct))
            {
                if (rows.Count.Equals(rowLimit))
                {
                    isTruncated = true;

                    command.Cancel();
                    break;
                }

                rows.Add([.. Enumerable.Range(0, reader.FieldCount).Select(index => reader.IsDBNull(index) ? null : reader.GetValue(index))]);
            }

            return new QueryResultResponseDto { Columns = columns, Rows = rows, IsTruncated = isTruncated };
        }
    }
}
