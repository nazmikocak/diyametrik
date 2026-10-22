using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;

namespace Diyametrik.Service.Abstract
{
    /// <summary>
    /// Lists and keeps the patients, and explains the risk of one of them.
    /// </summary>
    public interface IPatientService
    {
        /// <summary>
        /// Returns one page of the patients that match the filters.
        /// </summary>
        Task<PaginationResponseDto<PatientResponseDto>> GetAllAsync(PatientFilterRequestDto request, MeasurementFilterRequestDto filter, CancellationToken ct = default);

        /// <summary>
        /// Returns every patient that matches the filters as the bytes of a CSV file.
        /// </summary>
        Task<byte[]> ExportAsync(PatientFilterRequestDto request, MeasurementFilterRequestDto filter, CancellationToken ct = default);

        /// <summary>
        /// Returns how many patients each filter option would show.
        /// </summary>
        Task<IReadOnlyList<FilterCountResponseDto>> GetFilterCountsAsync(MeasurementFilterRequestDto filter, CancellationToken ct = default);

        /// <summary>
        /// Returns the patient with the risk and the most similar patients.
        /// </summary>
        Task<PatientDetailResponseDto> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Returns what the risk of the patient would be with the given values.
        /// </summary>
        Task<RiskSimulationResponseDto> SimulateRiskAsync(Guid id, RiskSimulationRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns the measured values in the age group of the patient.
        /// </summary>
        Task<IReadOnlyList<AgeGroupValueResponseDto>> GetAgeGroupValuesAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Adds a patient with the first measurement.
        /// </summary>
        Task<PatientResponseDto> CreateAsync(CreatePatientRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Changes the patient and the latest measurement.
        /// </summary>
        Task<PatientResponseDto> UpdateAsync(Guid id, UpdatePatientRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Removes the patient from every list and chart.
        /// </summary>
        Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}
