using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Models;

namespace Diyametrik.Repository.Abstract
{
    /// <summary>
    /// Reads the measurements and the totals behind the charts.
    /// </summary>
    /// <remarks>The filters are enum names joined with commas; <c>null</c> leaves a filter out.</remarks>
    public interface IMeasurementRepository
    {
        /// <summary>
        /// Returns the averages of the chosen patients, of all patients and of the diabetic ones.
        /// </summary>
        Task<MeasurementSummaryResponseDto?> GetSummaryAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            CancellationToken ct = default);

        /// <summary>
        /// Returns the number of the chosen patients in each risk group.
        /// </summary>
        Task<IReadOnlyList<RiskDistributionResponseDto>?> GetRiskDistributionAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            CancellationToken ct = default);

        /// <summary>
        /// Returns the average glucose of each age range, for the chosen patients and for all of them.
        /// </summary>
        Task<IReadOnlyList<GlucoseByAgeResponseDto>?> GetGlucoseByAgeAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            CancellationToken ct = default);

        /// <summary>
        /// Returns the glucose and body mass index of each chosen patient; patients without one of them are left out.
        /// </summary>
        Task<IReadOnlyList<GlucoseBmiPointResponseDto>?> GetGlucoseBmiPointsAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            CancellationToken ct = default);

        /// <summary>
        /// Returns the number of the chosen patients in each glucose range.
        /// </summary>
        Task<IReadOnlyList<GlucoseDistributionResponseDto>?> GetGlucoseDistributionAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            CancellationToken ct = default);

        /// <summary>
        /// Returns how many patients each filter option would show; the choices of the same filter are left out.
        /// </summary>
        Task<IReadOnlyList<FilterCountResponseDto>?> GetFilterCountsAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            CancellationToken ct = default);

        /// <summary>
        /// Returns the risk of the patient, or what it would be with the given values.
        /// </summary>
        /// <remarks>A <c>null</c> value keeps the patient's own; a missing measurement counts as the mean.</remarks>
        Task<RiskSimulationResponseDto?> GetRiskSimulationAsync(Guid patientId, int? glucose, decimal? bmi, int? age, CancellationToken ct = default);

        /// <summary>
        /// Returns the measured values in the age group of the patient, in ascending order.
        /// </summary>
        Task<IReadOnlyList<AgeGroupValueResponseDto>?> GetAgeGroupValuesAsync(Guid patientId, CancellationToken ct = default);

        /// <summary>
        /// Returns the measurements of the patient, the oldest one first.
        /// </summary>
        Task<IReadOnlyList<Measurement>?> GetAllByPatientIdAsync(Guid patientId, CancellationToken ct = default);

        /// <summary>
        /// Adds a measurement and returns it with its risk.
        /// </summary>
        Task<Measurement> CreateAsync(Measurement measurement, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Changes the values of a measurement and returns it with its risk.
        /// </summary>
        Task<Measurement> UpdateAsync(Measurement measurement, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Removes a measurement.
        /// </summary>
        Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
