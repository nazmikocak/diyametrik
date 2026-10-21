using Diyametrik.Service.Abstract;

namespace Diyametrik.Service.Concrete
{
    public sealed class ServiceManager : IServiceManager
    {
        public ServiceManager(IDashboardService dashboardService)
        {
            Dashboard = dashboardService;
        }


        public IDashboardService Dashboard { get; }
    }
}
