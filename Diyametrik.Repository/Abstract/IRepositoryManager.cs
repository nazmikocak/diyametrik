namespace Diyametrik.Repository.Abstract
{
    /// <summary>
    /// Gives the services all repositories in one place.
    /// </summary>
    public interface IRepositoryManager
    {
        IUserRepository User { get; }
        IPatientRepository Patient { get; }
        IMeasurementRepository Measurement { get; }
        IChatMessageRepository ChatMessage { get; }
        IChartCommentRepository ChartComment { get; }
        IVisitRepository Visit { get; }
    }
}
