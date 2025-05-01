using Dapper;
using Hospital.Entities.Models;
using Hospital.Repositories.Contracts;
using System.Data;
using System.Reflection;

namespace Hospital.Repositories.Dapper
{
    public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : EntityBase
    {
        protected IDbTransaction Transaction { get; }
        protected IDbConnection Connection => Transaction.Connection!;
        private readonly string _tableName;


        protected RepositoryBase(IDbTransaction transaction)
        {
            Transaction = transaction;
            _tableName = typeof(T).Name + "s";
        }


        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            var query = $"SELECT * FROM {_tableName}";
            return await Connection.QueryAsync<T>(query, transaction: Transaction);
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            var query = $"SELECT * FROM {_tableName} WHERE Id = @Id";
            return await Connection.QueryFirstOrDefaultAsync<T>(query, new { Id = id }, transaction: Transaction);
        }


        public virtual async Task CreateAsync(T entity)
        {
            entity.CreatedDate = DateTime.UtcNow;
            entity.UpdatedDate = null;

            var (columns, parameters, _) = GetInsertParameters(entity);
            var query = $@"INSERT INTO {_tableName} ({columns}) VALUES ({parameters});
                           SELECT CAST(SCOPE_IDENTITY() as int)";

            var newId = await Connection.ExecuteScalarAsync<int>(query, entity, transaction: Transaction);
            entity.Id = newId;
        }


        public virtual async Task UpdateAsync(T entity)
        {
            entity.UpdatedDate = DateTime.UtcNow;
            var (columns, _) = GetUpdateParameters(entity);
            var query = $"UPDATE {_tableName} SET {columns} WHERE Id = @Id";

            await Connection.ExecuteAsync(query, entity, transaction: Transaction);
        }


        public virtual async Task DeleteAsync(T entity)
        {
            var query = $"DELETE FROM {_tableName} WHERE Id = @Id";

            await Connection.ExecuteAsync(query, new { entity.Id }, transaction: Transaction);
        }


        // Helper: GetInsertParameters
        private (string columns, string parameters, object values) GetInsertParameters(T entity)
        {
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(
                    p => p.Name != nameof(EntityBase.Id) && 
                    !(p.GetGetMethod()?.IsVirtual ?? false) && 
                    p.GetGetMethod() != null && 
                    p.GetSetMethod() != null && 
                    !Attribute.IsDefined(p, typeof(System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute))
                )
                .ToArray();

            var columns = string.Join(", ", properties.Select(p => $"[{p.Name}]"));
            var parameters = string.Join(", ", properties.Select(p => "@" + p.Name));

            return (columns, parameters, entity);
        }


        // Helper: GetUpdateParameters
        private (string columns, object values) GetUpdateParameters(T entity)
        {
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.Name != nameof(EntityBase.Id) &&
                    p.Name != nameof(EntityBase.CreatedDate) &&
                    !(p.GetGetMethod()?.IsVirtual ?? false) &&
                    p.GetGetMethod() != null && p.GetSetMethod() != null &&
                    !Attribute.IsDefined(p, typeof(System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute))
                )
                .ToArray();

            var columns = string.Join(", ", properties.Select(p => $"[{p.Name}] = @{p.Name}"));

            return (columns, entity);
        }
    }
}