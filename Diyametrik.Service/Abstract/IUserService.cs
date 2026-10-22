using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;

namespace Diyametrik.Service.Abstract
{
    /// <summary>
    /// Lets the super admin add and remove managers and renew their passwords.
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Returns one page of the managers.
        /// </summary>
        Task<PaginationResponseDto<UserResponseDto>> GetAllAsync(UserFilterRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Adds a manager.
        /// </summary>
        /// <remarks>A new account is always an <c>Admin</c>; there is only one super admin.</remarks>
        Task<UserResponseDto> CreateAsync(CreateUserRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Renews a password and ends the open sessions of the account.
        /// </summary>
        Task<UserResponseDto> UpdatePasswordAsync(Guid id, UpdateUserPasswordRequestDto request, CancellationToken ct = default);

        /// <summary>
        /// Removes a manager; the super admin cannot be removed.
        /// </summary>
        Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}
