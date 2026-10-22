using Diyametrik.Repository.Abstract;

namespace Diyametrik.Repository.Concrete
{
    public sealed class RepositoryManager : IRepositoryManager
    {
        public RepositoryManager(
            IUserRepository userRepository,
            IPatientRepository patientRepository,
            IMeasurementRepository measurementRepository,
            IVisitRepository visitRepository)
        {
            User = userRepository;
            Patient = patientRepository;
            Measurement = measurementRepository;
            Visit = visitRepository;
        }


        public IUserRepository User { get; }
        public IPatientRepository Patient { get; }
        public IMeasurementRepository Measurement { get; }
        public IVisitRepository Visit { get; }
    }
}
