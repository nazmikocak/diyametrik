using Diyametrik.Repository.Abstract;

namespace Diyametrik.Repository.Concrete
{
    public sealed class RepositoryManager : IRepositoryManager
    {
        public RepositoryManager(IPatientRepository patientRepository, IMeasurementRepository measurementRepository)
        {
            Patient = patientRepository;
            Measurement = measurementRepository;
        }


        public IPatientRepository Patient { get; }
        public IMeasurementRepository Measurement { get; }
    }
}
