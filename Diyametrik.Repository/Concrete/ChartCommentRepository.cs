using System.Data;
using Dapper;
using Diyametrik.Entity.Models;
using Diyametrik.Repository.Abstract;

namespace Diyametrik.Repository.Concrete
{
    public sealed class ChartCommentRepository : IChartCommentRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public ChartCommentRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<ChartComment?> GetAsync(string chartType, string filterKey, Guid? patientId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            return await connection.QuerySingleOrDefaultAsync<ChartComment>(new CommandDefinition(
                "usp_get_chart_comment",
                new
                {
                    p_chart_type = chartType,
                    p_filter_key = filterKey,
                    p_patient_id = patientId
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<ChartComment> CreateAsync(ChartComment chartComment, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            return await unitOfWork.Connection.QuerySingleAsync<ChartComment>(new CommandDefinition(
                "usp_insert_chart_comment",
                new
                {
                    p_id = chartComment.Id,
                    p_patient_id = chartComment.PatientId,
                    p_chart_type = chartComment.ChartType,
                    p_filter_key = chartComment.FilterKey,
                    p_content = chartComment.Content
                },
                transaction: unitOfWork.Transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task DeleteAllAsync(IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await unitOfWork.Connection.ExecuteAsync(new CommandDefinition(
                "usp_delete_all_chart_comments",
                transaction: unitOfWork.Transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }
    }
}
