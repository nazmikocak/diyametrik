using System.Data;
using Dapper;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Repository.Abstract;

namespace Diyametrik.Repository.Concrete
{
    public sealed class MeasurementRepository : IMeasurementRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public MeasurementRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<MeasurementSummaryResponseDto?> GetSummaryAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            return await connection.QuerySingleOrDefaultAsync<MeasurementSummaryResponseDto>(new CommandDefinition(
                "usp_get_measurement_summary",
                new
                {
                    p_age_groups = ageGroups,
                    p_bmi_groups = bmiGroups,
                    p_glucose_groups = glucoseGroups,
                    p_pregnancy_groups = pregnancyGroups,
                    p_risk_levels = riskLevels,
                    p_has_diabetes = hasDiabetes
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<RiskDistributionResponseDto>?> GetRiskDistributionAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            var rows = await connection.QueryAsync<RiskDistributionResponseDto>(new CommandDefinition(
                "usp_get_risk_distribution",
                new
                {
                    p_age_groups = ageGroups,
                    p_bmi_groups = bmiGroups,
                    p_glucose_groups = glucoseGroups,
                    p_pregnancy_groups = pregnancyGroups,
                    p_risk_levels = riskLevels,
                    p_has_diabetes = hasDiabetes
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
            var items = rows.AsList();

            return items.Count > 0 ? items : null;
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<GlucoseByAgeResponseDto>?> GetGlucoseByAgeAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            var rows = await connection.QueryAsync<GlucoseByAgeResponseDto>(new CommandDefinition(
                "usp_get_glucose_by_age",
                new
                {
                    p_age_groups = ageGroups,
                    p_bmi_groups = bmiGroups,
                    p_glucose_groups = glucoseGroups,
                    p_pregnancy_groups = pregnancyGroups,
                    p_risk_levels = riskLevels,
                    p_has_diabetes = hasDiabetes
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
            var items = rows.AsList();

            return items.Count > 0 ? items : null;
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<GlucoseBmiPointResponseDto>?> GetGlucoseBmiPointsAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            var rows = await connection.QueryAsync<GlucoseBmiPointResponseDto>(new CommandDefinition(
                "usp_get_glucose_bmi_points",
                new
                {
                    p_age_groups = ageGroups,
                    p_bmi_groups = bmiGroups,
                    p_glucose_groups = glucoseGroups,
                    p_pregnancy_groups = pregnancyGroups,
                    p_risk_levels = riskLevels,
                    p_has_diabetes = hasDiabetes
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
            var items = rows.AsList();

            return items.Count > 0 ? items : null;
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<GlucoseDistributionResponseDto>?> GetGlucoseDistributionAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            var rows = await connection.QueryAsync<GlucoseDistributionResponseDto>(new CommandDefinition(
                "usp_get_glucose_distribution",
                new
                {
                    p_age_groups = ageGroups,
                    p_bmi_groups = bmiGroups,
                    p_glucose_groups = glucoseGroups,
                    p_pregnancy_groups = pregnancyGroups,
                    p_risk_levels = riskLevels,
                    p_has_diabetes = hasDiabetes
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
            var items = rows.AsList();

            return items.Count > 0 ? items : null;
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<FilterCountResponseDto>?> GetFilterCountsAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            var rows = await connection.QueryAsync<FilterCountResponseDto>(new CommandDefinition(
                "usp_get_filter_counts",
                new
                {
                    p_age_groups = ageGroups,
                    p_bmi_groups = bmiGroups,
                    p_glucose_groups = glucoseGroups,
                    p_pregnancy_groups = pregnancyGroups,
                    p_risk_levels = riskLevels,
                    p_has_diabetes = hasDiabetes
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
            var items = rows.AsList();

            return items.Count > 0 ? items : null;
        }


        /// <inheritdoc />
        public async Task<RiskSimulationResponseDto?> GetRiskSimulationAsync(Guid patientId, int? glucose, decimal? bmi, int? age, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            return await connection.QuerySingleOrDefaultAsync<RiskSimulationResponseDto>(new CommandDefinition(
                "usp_get_risk_simulation",
                new
                {
                    p_patient_id = patientId,
                    p_glucose = glucose,
                    p_bmi = bmi,
                    p_age = age
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<AgeGroupValueResponseDto>?> GetAgeGroupValuesAsync(Guid patientId, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            var rows = await connection.QueryAsync<AgeGroupValueResponseDto>(new CommandDefinition(
                "usp_get_age_group_values",
                new { p_patient_id = patientId },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
            var items = rows.AsList();

            return items.Count > 0 ? items : null;
        }
    }
}
