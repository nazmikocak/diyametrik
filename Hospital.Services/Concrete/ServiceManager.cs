using Hospital.Repositories.Contracts;
using Hospital.Services.Abstract;

namespace Hospital.Services.Concrete
{
    public class ServiceManager : IServiceManager
    {
        private readonly IRepositoryManager _repositoryManager;
        private IDiabetesService? _diabetesService;
        private IDoctorService? _doctorService;
        private IPatientService? _patientService;


        public ServiceManager(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }


        public IDiabetesService Diabetes
        {
            get
            {
                _diabetesService ??= new DiabetesService(_repositoryManager);
                return _diabetesService;
            }
        }


        public IDoctorService Doctor
        {
            get
            {
                _doctorService ??= new DoctorService(_repositoryManager);
                return _doctorService;
            }
        }


        public IPatientService Patient
        {
            get
            {
                _patientService ??= new PatientService(_repositoryManager);
                return _patientService;
            }
        }
    }
}