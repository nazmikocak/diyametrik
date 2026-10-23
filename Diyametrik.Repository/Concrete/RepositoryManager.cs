using Diyametrik.Repository.Abstract;

namespace Diyametrik.Repository.Concrete
{
    public sealed class RepositoryManager : IRepositoryManager
    {
        public RepositoryManager(
            IUserRepository userRepository,
            IPatientRepository patientRepository,
            IMeasurementRepository measurementRepository,
            IChatMessageRepository chatMessageRepository,
            IChartCommentRepository chartCommentRepository,
            IVisitRepository visitRepository)
        {
            User = userRepository;
            Patient = patientRepository;
            Measurement = measurementRepository;
            ChatMessage = chatMessageRepository;
            ChartComment = chartCommentRepository;
            Visit = visitRepository;
        }


        public IUserRepository User { get; }
        public IPatientRepository Patient { get; }
        public IMeasurementRepository Measurement { get; }
        public IChatMessageRepository ChatMessage { get; }
        public IChartCommentRepository ChartComment { get; }
        public IVisitRepository Visit { get; }
    }
}
