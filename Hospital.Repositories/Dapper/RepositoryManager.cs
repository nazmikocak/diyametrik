using Hospital.Repositories.Contracts;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Hospital.Repositories.Dapper
{
    public sealed class RepositoryManager : IRepositoryManager
    {
        private readonly IDbConnection _connection;
        private IDbTransaction? _transaction;
        private readonly Lazy<IPatientRepository> _patientRepository;
        private readonly Lazy<IDoctorRepository> _doctorRepository;
        private readonly Lazy<IDiabetesRepository> _diabetesRepository;

        public RepositoryManager(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Database connection string 'DefaultConnection' not found in configuration.");
            }
            _connection = new SqlConnection(connectionString);
            _connection.Open();

            _patientRepository = new Lazy<IPatientRepository>(() => new PatientRepository(_transaction!));
            _doctorRepository = new Lazy<IDoctorRepository>(() => new DoctorRepository(_transaction!));
            _diabetesRepository = new Lazy<IDiabetesRepository>(() => new DiabetesRepository(_transaction!));
        }


        public IPatientRepository Patient => _patientRepository.Value;


        public IDoctorRepository Doctor => _doctorRepository.Value;


        public IDiabetesRepository Diabetes => _diabetesRepository.Value;


        public async Task BeginTransactionAsync()
        {
            if (_transaction != null)
            {
                return;
            }

            if (_connection.State != ConnectionState.Open)
            {
                await (_connection as SqlConnection)!.OpenAsync();
            }

            _transaction = _connection.BeginTransaction();
        }


        public async Task CommitAsync()
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException("Transaction has not been started or already completed.");
            }

            try
            {
                await Task.Run(() => _transaction.Commit());
            }
            catch
            {
                await RollbackAsync();
                throw;
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }



        public async Task RollbackAsync()
        {
            if (_transaction == null)
            {
                return;
            }

            try
            {
                await Task.Run(() => _transaction.Rollback());
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }


        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }


        private bool _disposed = false;


        private void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _transaction?.Dispose();
                    _connection?.Dispose();
                }
                _disposed = true;
            }
        }


        ~RepositoryManager()
        {
            Dispose(false);
        }
    }
}