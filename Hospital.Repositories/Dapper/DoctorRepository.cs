using Dapper;
using Hospital.Entities.Models;
using Hospital.Repositories.Contracts;
using System.Data;

namespace Hospital.Repositories.Dapper
{
    public class DoctorRepository : RepositoryBase<Doctor>, IDoctorRepository
    {
        public DoctorRepository(IDbConnection connection, IDbTransaction? transaction)
            : base(connection, transaction)
        {
        }


        public async Task CreateDoctorAsync(Doctor doctor)
        {
            await CreateAsync(doctor);
        }


        public async Task UpdateDoctorAsync(Doctor doctor)
        {
            await UpdateAsync(doctor);
        }


        public async Task DeleteDoctorAsync(Doctor doctor)
        {
            await DeleteAsync(doctor);
        }


        public async Task<Doctor?> GetDoctorByEmailAsync(string email)
        {
            var query = "SELECT * FROM Doctors WHERE Email = @Email";

            return await _connection.QueryFirstOrDefaultAsync<Doctor>(
                query, 
                new { Email = email }, 
                transaction: _transaction
            );
        }
    }
}