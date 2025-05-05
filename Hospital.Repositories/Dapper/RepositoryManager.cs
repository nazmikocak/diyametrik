using Hospital.Repositories.Contracts;
using System.Data;

namespace Hospital.Repositories.Dapper
{
    public sealed class RepositoryManager : IRepositoryManager
    {
        private IDbTransaction? _transaction;
        private readonly IDbConnection _connection;
        private IDoctorRepository? _doctorRepository;
        private IPatientRepository? _patientRepository;
        private IDiabetesRepository? _diabetesRepository;


        public RepositoryManager(IDbConnection connection)
        {
            _connection = connection;
        }


        public IDoctorRepository Doctor
        {
            get
            {
                _doctorRepository ??= new DoctorRepository(_connection, _transaction);
                return _doctorRepository;
            }
        }


        public IPatientRepository Patient
        {
            get
            {
                _patientRepository ??= new PatientRepository(_connection, _transaction);
                return _patientRepository;
            }
        }


        public IDiabetesRepository Diabetes
        {
            get
            {
                _diabetesRepository ??= new DiabetesRepository(_connection, _transaction);
                return _diabetesRepository;
            }
        }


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