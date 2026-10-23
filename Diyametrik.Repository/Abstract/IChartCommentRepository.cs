using Diyametrik.Entity.Models;

namespace Diyametrik.Repository.Abstract
{
    /// <summary>
    /// Stores the comments that the agent wrote for the charts.
    /// </summary>
    public interface IChartCommentRepository
    {
        /// <summary>
        /// Returns the comment of a chart with the same filters.
        /// </summary>
        Task<ChartComment?> GetAsync(string chartType, string filterKey, Guid? patientId, CancellationToken ct = default);

        /// <summary>
        /// Saves the comment of a chart. A chart with the same filters has one comment.
        /// </summary>
        Task<ChartComment> CreateAsync(ChartComment chartComment, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Removes every comment; called when a patient or a measurement changes.
        /// </summary>
        Task DeleteAllAsync(IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
