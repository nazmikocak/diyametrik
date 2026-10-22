using Diyametrik.Entity.Models;

namespace Diyametrik.Repository.Abstract
{
    /// <summary>
    /// Reads the patients together with their latest measurements.
    /// </summary>
    /// <remarks>The filters are enum names joined with commas; <c>null</c> leaves a filter out.</remarks>
    public interface IPatientRepository
    {
        /// <summary>
        /// Returns one page of the patients that match the filters.
        /// </summary>
        /// <remarks>Patients without the sorted measurement come last in both directions; an unknown sort means the name.</remarks>
        Task<IReadOnlyList<Patient>?> GetAllAsync(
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
            CancellationToken ct = default);

        /// <summary>
        /// Returns how many patients match the filters.
        /// </summary>
        Task<int> GetCountAsync(
            string? ageGroups,
            string? bmiGroups,
            string? glucoseGroups,
            string? pregnancyGroups,
            string? riskLevels,
            bool? hasDiabetes,
            string? search,
            CancellationToken ct = default);

        /// <summary>
        /// Returns the patient, or <c>null</c> when there is no such patient.
        /// </summary>
        Task<Patient?> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Returns the patients whose risk values are the closest to those of the patient, the closest one first.
        /// </summary>
        Task<IReadOnlyList<Patient>?> GetAllSimilarAsync(Guid id, int limit, CancellationToken ct = default);
    }
}
