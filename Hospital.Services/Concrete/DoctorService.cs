using Hospital.Repositories.Contracts;
using Hospital.Services.Abstract;

namespace Hospital.Services.Concrete
{
    public sealed class DoctorService : IDoctorService
    {
        private readonly IRepositoryManager _repositoryManager;

        public DoctorService(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        // TODO: Servis metotları eklenecek.
    }
}