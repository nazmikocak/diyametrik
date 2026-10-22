using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;

namespace Diyametrik.Service.Abstract
{
    /// <summary>
    /// Checks who signs in and whether an open session is still valid.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Checks the e-mail address and the password, and records the sign-in.
        /// </summary>
        /// <remarks>The first sign-in of the super admin stores the e-mail address and the password of the settings; after that they are not used.</remarks>
        Task<SessionResponseDto> LogInAsync(LogInRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Returns the current state of an account, or <c>null</c> when it can no longer be used.
        /// </summary>
        Task<SessionResponseDto?> GetSessionAsync(Guid userId, CancellationToken ct = default);
    }
}
