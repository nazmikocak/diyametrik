using Diyametrik.Entity.Models;

namespace Diyametrik.Repository.Abstract
{
    /// <summary>
    /// Reads and writes the accounts of the managers.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Returns one page of the managers whose name or e-mail address holds the text.
        /// </summary>
        /// <remarks>Without a sort the super admin comes first.</remarks>
        Task<IReadOnlyList<User>?> GetAllAsync(string? search, string? sort, string? direction, int offset, int limit, CancellationToken ct = default);

        /// <summary>
        /// Returns how many managers match the search.
        /// </summary>
        Task<int> GetCountAsync(string? search, CancellationToken ct = default);

        /// <summary>
        /// Returns the manager, or <c>null</c> when the account was removed.
        /// </summary>
        Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);

        /// <summary>
        /// Returns the manager with the e-mail address.
        /// </summary>
        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);

        /// <summary>
        /// Adds a manager.
        /// </summary>
        Task<User> CreateAsync(User user, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Changes the password.
        /// </summary>
        /// <remarks><c>UpdatedAt</c> changes with it, which ends the open sessions of the account.</remarks>
        Task<User> UpdatePasswordAsync(Guid id, string passwordHash, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Gives the super admin the first e-mail address and password; <c>null</c> when the account already has a password.
        /// </summary>
        Task<User?> ActivateSuperAdminAsync(string email, string passwordHash, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Writes the time of a sign-in without touching <c>UpdatedAt</c>.
        /// </summary>
        Task<User> UpdateLastLoginAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default);

        /// <summary>
        /// Removes a manager.
        /// </summary>
        /// <remarks>The database rejects removing the super admin.</remarks>
        Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default);
    }
}
