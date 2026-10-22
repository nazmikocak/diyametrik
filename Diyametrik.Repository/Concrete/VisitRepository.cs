using System.Data;
using Dapper;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Models;
using Diyametrik.Repository.Abstract;

namespace Diyametrik.Repository.Concrete
{
    public sealed class VisitRepository : IVisitRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public VisitRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<Visit> CreateAsync(Visit visit, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            return await unitOfWork.Connection.QuerySingleAsync<Visit>(new CommandDefinition(
                "usp_insert_visit",
                new
                {
                    p_id = visit.Id,
                    p_visitor_hash = visit.VisitorHash,
                    p_path = visit.Path,
                    p_referrer_host = visit.ReferrerHost,
                    p_device = visit.Device.ToString()
                },
                transaction: unitOfWork.Transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<VisitSummaryResponseDto?> GetSummaryAsync(DateTime todayStart, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            return await connection.QuerySingleOrDefaultAsync<VisitSummaryResponseDto>(new CommandDefinition(
                "usp_get_visit_summary",
                new { p_today_start = todayStart },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<VisitorsByDayResponseDto>?> GetVisitorsByDayAsync(DateOnly firstDay, DateTime start, int dayCount, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            var rows = await connection.QueryAsync<VisitorsByDayResponseDto>(new CommandDefinition(
                "usp_get_visitors_by_day",
                new
                {
                    p_first_day = firstDay,
                    p_start = start,
                    p_day_count = dayCount
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
            var items = rows.AsList();

            return items.Count > 0 ? items : null;
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<VisitsByPageResponseDto>?> GetVisitsByPageAsync(DateTime start, int limit, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            var rows = await connection.QueryAsync<VisitsByPageResponseDto>(new CommandDefinition(
                "usp_get_visits_by_page",
                new { p_start = start, p_limit = limit },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
            var items = rows.AsList();

            return items.Count > 0 ? items : null;
        }
    }
}
