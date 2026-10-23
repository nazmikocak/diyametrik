using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;

namespace Diyametrik.Service.Abstract
{
    /// <summary>
    /// Comments on the charts with the comment agent.
    /// </summary>
    public interface IChartCommentService
    {
        /// <summary>
        /// Returns the comment of a chart, writing it when the same chart and filters have none yet.
        /// </summary>
        /// <remarks>The data is read here; the request says only which chart it is. A patient's name is not sent to the model.</remarks>
        Task<ChartCommentResponseDto> GetOrCreateAsync(ChartCommentRequestDto request, CancellationToken ct = default);
    }
}
