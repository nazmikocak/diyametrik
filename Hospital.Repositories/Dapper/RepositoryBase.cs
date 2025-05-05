using Dapper;
using Hospital.Entities.Models;
using Hospital.Repositories.Contracts;
using System.Data;

namespace Hospital.Repositories.Dapper
{
    public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : EntityBase
    {
        private readonly string _tableName;
        protected readonly IDbConnection _connection;
        protected readonly IDbTransaction _transaction;


        protected RepositoryBase(IDbConnection connection, IDbTransaction transaction)
        {
            _connection = connection;
            _transaction = transaction;
            _tableName = typeof(T).Name;
        }


        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var query = $"SELECT * FROM {_tableName}";
            return await _connection.QueryAsync<T>(query, transaction: _transaction);
        }


        public async Task<T?> GetByIdAsync(int id)
        {
            var query = $"SELECT * FROM {_tableName} WHERE Id = @Id";
            return await _connection.QueryFirstOrDefaultAsync<T>(query, new { Id = id }, transaction: _transaction);
        }


        public async Task CreateAsync(T entity)
        {
            var properties = typeof(T).GetProperties()
                            .Where(p => p.Name != "Id" && !p.Name.EndsWith("Id"))
                            .ToList();

            string columnNames = string.Join(", ", properties.Select(p => p.Name));
            string parameterNames = string.Join(", ", properties.Select(p => "@" + p.Name));

            string query = $"INSERT INTO {_tableName} ({columnNames}) VALUES ({parameterNames});" +
                          "SELECT CAST(SCOPE_IDENTITY() as int)";

            int id = await _connection.ExecuteScalarAsync<int>(query, entity, transaction: _transaction);
            entity.Id = id;
        }


        public async Task UpdateAsync(T entity)
        {
            var properties = typeof(T).GetProperties()
                            .Where(p => p.Name != "Id" && !p.Name.EndsWith("Id"))
                            .ToList();

            string updateColumns = string.Join(", ", properties.Select(p => $"{p.Name} = @{p.Name}"));
            entity.UpdatedDate = DateTime.Now;

            string query = $"UPDATE {_tableName} SET {updateColumns} WHERE Id = @Id";

            await _connection.ExecuteAsync(query, entity, transaction: _transaction);
        }


        public async Task DeleteAsync(T entity)
        {
            string query = $"DELETE FROM {_tableName} WHERE Id = @Id";

            await _connection.ExecuteAsync(query, new { entity.Id }, transaction: _transaction);
        }
    }
}