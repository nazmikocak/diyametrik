using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Models;

namespace Diyametrik.Repository.Abstract
{
    /// <summary>
    /// Records the opened pages and counts them for the managers.
    /// </summary>
    /// <remarks>A day begins at midnight in Turkey; the start times are given in UTC.</remarks>
    public interface IVisitRepository
    {
        /// <summary>
        /// Records one opened page.
        /// </summary>
        Task<Visit> CreateAsync(Visit visit, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Returns the visitors, opened pages and questions of today and of yesterday.
        /// </summary>
        Task<VisitSummaryResponseDto?> GetSummaryAsync(DateTime todayStart, CancellationToken ct = default);

        /// <summary>
        /// Returns the visitors of each day, also of the days without any.
        /// </summary>
        Task<IReadOnlyList<VisitorsByDayResponseDto>?> GetVisitorsByDayAsync(DateOnly firstDay, DateTime start, int dayCount, CancellationToken ct = default);

        /// <summary>
        /// Returns the most opened pages; all patient pages count as <c>/hastalar/{id}</c>.
        /// </summary>
        Task<IReadOnlyList<VisitsByPageResponseDto>?> GetVisitsByPageAsync(DateTime start, int limit, CancellationToken ct = default);
    }
}
