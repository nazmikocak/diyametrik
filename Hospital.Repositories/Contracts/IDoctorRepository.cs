using Hospital.Entities.Models;

namespace Hospital.Repositories.Contracts
{
    public interface IDoctorRepository : IRepositoryBase<Doctor>
    {
        Task CreateDoctorAsync(Doctor doctor);

        Task UpdateDoctorAsync(Doctor doctor);

        Task DeleteDoctorAsync(Doctor doctor);

        Task<Doctor?> GetDoctorByEmailAsync(string email);
    }
}