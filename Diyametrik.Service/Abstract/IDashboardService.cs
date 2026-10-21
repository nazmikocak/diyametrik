using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;

namespace Diyametrik.Service.Abstract
{
    /// <summary>
    /// Collects the numbers of the dashboard and of the comparison page.
    /// </summary>
    public interface IDashboardService
    {
        /// <summary>
        /// Returns everything the dashboard shows for the chosen patients.
        /// </summary>
        Task<DashboardResponseDto> GetAsync(MeasurementFilterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns the same kind of numbers for two groups of patients.
        /// </summary>
        Task<ComparisonResponseDto> CompareAsync(ComparisonRequestDto request, CancellationToken ct = default);
    }
}
