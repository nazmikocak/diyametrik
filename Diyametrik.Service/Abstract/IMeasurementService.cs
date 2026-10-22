using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;

namespace Diyametrik.Service.Abstract
{
    /// <summary>
    /// Keeps the measurements of a patient.
    /// </summary>
    public interface IMeasurementService
    {
        /// <summary>
        /// Returns the measurements of the patient, the oldest one first.
        /// </summary>
        Task<IReadOnlyList<MeasurementResponseDto>> GetAllAsync(Guid patientId, CancellationToken ct = default);

        /// <summary>
        /// Adds a measurement; a patient can have one on a day.
        /// </summary>
        Task<MeasurementResponseDto> CreateAsync(Guid patientId, CreateMeasurementRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Removes a measurement; the only one of a patient cannot be removed.
        /// </summary>
        Task DeleteAsync(Guid patientId, Guid id, CancellationToken ct = default);
    }
}
