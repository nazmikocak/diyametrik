using Hospital.Repositories.Contracts;
using Hospital.Services.Abstract;

namespace Hospital.Services.Concrete
{
    public sealed class PatientService : IPatientService
    {
        private readonly IRepositoryManager _repositoryManager;

        public PatientService(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        // TODO: Servis metotları eklenecek.
    }
}
