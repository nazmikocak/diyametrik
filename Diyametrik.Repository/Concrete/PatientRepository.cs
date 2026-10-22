using System.Data;
using Dapper;
using Diyametrik.Entity.Models;
using Diyametrik.Repository.Abstract;

namespace Diyametrik.Repository.Concrete
{
    public sealed class PatientRepository : IPatientRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public PatientRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<Patient>?> GetAllAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            string? search,
            string? sort,
            string? direction,
            int offset,
            int limit,
            CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            var rows = await connection.QueryAsync<Patient, Measurement, Patient>(
                new CommandDefinition(
                    "usp_get_all_patients",
                    new
                    {
                        p_age_groups = ageGroups,
                        p_bmi_groups = bmiGroups,
                        p_glucose_groups = glucoseGroups,
                        p_pregnancy_groups = pregnancyGroups,
                        p_risk_levels = riskLevels,
                        p_has_diabetes = hasDiabetes,
                        p_search = search,
                        p_sort = sort,
                        p_direction = direction,
                        p_offset = offset,
                        p_limit = limit
                    },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct),
                (patient, measurement) =>
                {
                    patient.LatestMeasurement = measurement;
                    return patient;
                });
            var items = rows.AsList();

            return items.Count > 0 ? items : null;
        }


        /// <inheritdoc />
        public async Task<int> GetCountAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            string? search,
            CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            return await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "usp_get_patient_count",
                new
                {
                    p_age_groups = ageGroups,
                    p_bmi_groups = bmiGroups,
                    p_glucose_groups = glucoseGroups,
                    p_pregnancy_groups = pregnancyGroups,
                    p_risk_levels = riskLevels,
                    p_has_diabetes = hasDiabetes,
                    p_search = search
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<Patient?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            var rows = await connection.QueryAsync<Patient, Measurement, Patient>(
                new CommandDefinition(
                    "usp_get_patient_by_id",
                    new { p_id = id },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct),
                (patient, measurement) =>
                {
                    patient.LatestMeasurement = measurement;
                    return patient;
                });

            return rows.SingleOrDefault();
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<Patient>?> GetAllSimilarAsync(Guid id, int limit, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            var rows = await connection.QueryAsync<Patient, Measurement, Patient>(
                new CommandDefinition(
                    "usp_get_all_similar_patients",
                    new { p_id = id, p_limit = limit },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct),
                (patient, measurement) =>
                {
                    patient.LatestMeasurement = measurement;
                    return patient;
                });
            var items = rows.AsList();

            return items.Count > 0 ? items : null;
        }


        /// <inheritdoc />
        public async Task<Patient> CreateAsync(Patient patient, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            return await unitOfWork.Connection.QuerySingleAsync<Patient>(new CommandDefinition(
                "usp_insert_patient",
                new
                {
                    p_id = patient.Id,
                    p_first_name = patient.FirstName,
                    p_last_name = patient.LastName,
                    p_birth_date = patient.BirthDate
                },
                transaction: unitOfWork.Transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<Patient> UpdateAsync(Patient patient, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            return await unitOfWork.Connection.QuerySingleAsync<Patient>(new CommandDefinition(
                "usp_update_patient",
                new
                {
                    p_id = patient.Id,
                    p_first_name = patient.FirstName,
                    p_last_name = patient.LastName,
                    p_birth_date = patient.BirthDate
                },
                transaction: unitOfWork.Transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await unitOfWork.Connection.ExecuteAsync(new CommandDefinition(
                "usp_delete_patient",
                new { p_id = id },
                transaction: unitOfWork.Transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }
    }
}
