using Diyametrik.Service.Abstract;

namespace Diyametrik.Service.Concrete
{
    public sealed class ServiceManager : IServiceManager
    {
        public ServiceManager(IDashboardService dashboardService, IPatientService patientService)
        {
            Dashboard = dashboardService;
            Patient = patientService;
        }


        public IDashboardService Dashboard { get; }
        public IPatientService Patient { get; }
    }
}
