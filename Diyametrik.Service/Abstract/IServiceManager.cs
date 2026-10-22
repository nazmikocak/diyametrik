namespace Diyametrik.Service.Abstract
{
    /// <summary>
    /// Gives the controllers all services in one place.
    /// </summary>
    public interface IServiceManager
    {
        IDashboardService Dashboard { get; }
        IPatientService Patient { get; }
    }
}
