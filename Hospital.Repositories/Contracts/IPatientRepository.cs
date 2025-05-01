using Hospital.Entities.Models;

namespace Hospital.Repositories.Contracts
{
    public interface IPatientRepository : IRepositoryBase<Patient>
    {
        Task<IEnumerable<Patient>> GetAllPatientAsync();

        Task<Patient?> GetPatientByIdAsync(int id);

        Task CreatePatientAsync(Patient patient);

        Task UpdatePatientAsync(Patient patient);

        Task DeletePatientAsync(Patient patient);

        Task<IEnumerable<Patient>> SearchPatientsAsync(string searchTerm);
    }
}