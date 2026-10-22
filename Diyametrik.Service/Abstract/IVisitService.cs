using Diyametrik.Entity.Enums;

namespace Diyametrik.Service.Abstract
{
    /// <summary>
    /// Records the opened pages.
    /// </summary>
    public interface IVisitService
    {
        /// <summary>
        /// Records one opened page.
        /// </summary>
        Task CreateAsync(string visitorHash, string path, string? referrerHost, DeviceType device, CancellationToken ct = default);
    }
}
