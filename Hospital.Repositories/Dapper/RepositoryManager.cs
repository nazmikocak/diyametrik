using Hospital.Repositories.Contracts;
using System.Data;

namespace Hospital.Repositories.Dapper
{
    public sealed class RepositoryManager : IRepositoryManager
    {
        private readonly IDbConnection _connection;
        private IDbTransaction? _transaction;


        public RepositoryManager(IDbConnection connection)
        {
            _connection = connection;
        }


        public IDoctorRepository Doctor => new DoctorRepository(_connection, _transaction);


        public IPatientRepository Patient => new PatientRepository(_connection, _transaction);


        public IDiabetesRepository Diabetes => new DiabetesRepository(_connection, _transaction);


        public void BeginTransaction()
        {
            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            _transaction = _connection.BeginTransaction();
        }


        public void Commit()
        {
            try
            {
                _transaction?.Commit();
            }
            catch
            {
                _transaction?.Rollback();
                throw;
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }


        public void Rollback()
        {
            try
            {
                _transaction?.Rollback();
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }


        public void Dispose()
        {
            _transaction?.Dispose();
            _connection?.Dispose();
        }
    }
}