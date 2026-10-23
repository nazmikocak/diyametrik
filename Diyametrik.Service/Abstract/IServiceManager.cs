namespace Diyametrik.Service.Abstract
{
    /// <summary>
    /// Gives the controllers all services in one place.
    /// </summary>
    public interface IServiceManager
    {
        IAuthService Auth { get; }
        IUserService User { get; }
        IDashboardService Dashboard { get; }
        IPatientService Patient { get; }
        IMeasurementService Measurement { get; }
        IChatMessageService ChatMessage { get; }
        IChartCommentService ChartComment { get; }
        IVisitService Visit { get; }
    }
}
