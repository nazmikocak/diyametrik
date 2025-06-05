using Hospital.Services.Abstract;

namespace Hospital.Services.Concrete
{
    public class ServiceManager : IServiceManager
    {
        private readonly IDiabetesService _diabetesService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;


        public ServiceManager(IDiabetesService diabetesService,
            IPatientService patientService,
            IDoctorService doctorService)
        {
            _diabetesService = diabetesService;
            _patientService = patientService;
            _doctorService = doctorService;
        }


        public IDiabetesService Diabetes => _diabetesService;


        public IPatientService Patient => _patientService;


        public IDoctorService Doctor => _doctorService;
    }
}