using System.Data;
using Dapper;
using Diyametrik.Entity.Models;
using Diyametrik.Repository.Abstract;

namespace Diyametrik.Repository.Concrete
{
    public sealed class UserRepository : IUserRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;


        public UserRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<User>?> GetAllAsync(string? search, string? sort, string? direction, int offset, int limit, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            var rows = await connection.QueryAsync<User>(new CommandDefinition(
                "usp_get_all_users",
                new
                {
                    p_search = search,
                    p_sort = sort,
                    p_direction = direction,
                    p_offset = offset,
                    p_limit = limit
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
            var items = rows.AsList();

            return items.Count > 0 ? items : null;
        }


        /// <inheritdoc />
        public async Task<int> GetCountAsync(string? search, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            return await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "usp_get_user_count",
                new { p_search = search },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            return await connection.QuerySingleOrDefaultAsync<User>(new CommandDefinition(
                "usp_get_user_by_id",
                new { p_id = id },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            await using var connection = await _connectionFactory.OpenAsync(ct);

            return await connection.QuerySingleOrDefaultAsync<User>(new CommandDefinition(
                "usp_get_user_by_email",
                new { p_email = email },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<User> CreateAsync(User user, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            return await unitOfWork.Connection.QuerySingleAsync<User>(new CommandDefinition(
                "usp_insert_user",
                new
                {
                    p_id = user.Id,
                    p_role = user.Role.ToString(),
                    p_first_name = user.FirstName,
                    p_last_name = user.LastName,
                    p_email = user.Email,
                    p_password_hash = user.PasswordHash
                },
                transaction: unitOfWork.Transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<User> UpdatePasswordAsync(Guid id, string passwordHash, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            return await unitOfWork.Connection.QuerySingleAsync<User>(new CommandDefinition(
                "usp_update_user_password",
                new { p_id = id, p_password_hash = passwordHash },
                transaction: unitOfWork.Transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<User?> ActivateSuperAdminAsync(string email, string passwordHash, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            return await unitOfWork.Connection.QuerySingleOrDefaultAsync<User>(new CommandDefinition(
                "usp_activate_super_admin",
                new { p_email = email, p_password_hash = passwordHash },
                transaction: unitOfWork.Transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task<User> UpdateLastLoginAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            return await unitOfWork.Connection.QuerySingleAsync<User>(new CommandDefinition(
                "usp_update_user_last_login",
                new { p_id = id },
                transaction: unitOfWork.Transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, IUnitOfWork unitOfWork, CancellationToken ct = default)
        {
            await unitOfWork.Connection.ExecuteAsync(new CommandDefinition(
                "usp_delete_user",
                new { p_id = id },
                transaction: unitOfWork.Transaction,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        }
    }
}
