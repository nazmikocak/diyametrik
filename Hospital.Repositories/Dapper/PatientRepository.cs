using Dapper;
using Hospital.Entities.Models;
using Hospital.Repositories.Contracts;
using System.Data;

namespace Hospital.Repositories.Dapper
{
    public class PatientRepository : RepositoryBase<Patient>, IPatientRepository
    {
        public PatientRepository(IDbConnection connection, IDbTransaction? transaction)
            : base(connection, transaction)
        {
        }


        public async Task<Patient?> GetPatientByIdAsync(int id)
        {
            return await GetByIdAsync(id);
        }


        public async Task CreatePatientAsync(Patient patient)
        {
            await CreateAsync(patient);
        }


        public async Task UpdatePatientAsync(Patient patient)
        {
            await UpdateAsync(patient);
        }


        public async Task DeletePatientAsync(Patient patient)
        {
            await DeleteAsync(patient);
        }


        // TODO: GetAllPatientAsync metodu eklenecek fakat sayfalamaya göre.
        public async Task<IEnumerable<Patient>> GetAllPatientAsync()
        {
            throw new NotImplementedException();
        }


        public async Task<IEnumerable<Patient>> SearchPatientsAsync(string searchTerm)
        {
            var query = @"SELECT * FROM Patients WHERE FirstName LIKE @SearchTerm OR LastName LIKE @SearchTerm OR CitizenshipNumber LIKE @SearchTerm";

            return await _connection.QueryAsync<Patient>(
                query, 
                new { SearchTerm = $"%{searchTerm}%" }, 
                transaction: _transaction
            );
        }
    }
}