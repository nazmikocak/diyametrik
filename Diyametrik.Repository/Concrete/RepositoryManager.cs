using Diyametrik.Repository.Abstract;

namespace Diyametrik.Repository.Concrete
{
    public sealed class RepositoryManager : IRepositoryManager
    {
        public RepositoryManager(IMeasurementRepository measurementRepository)
        {
            Measurement = measurementRepository;
        }


        public IMeasurementRepository Measurement { get; }
    }
}
