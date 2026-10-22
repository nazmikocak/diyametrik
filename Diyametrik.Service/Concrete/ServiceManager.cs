using Diyametrik.Service.Abstract;

namespace Diyametrik.Service.Concrete
{
    public sealed class ServiceManager : IServiceManager
    {
        public ServiceManager(
            IAuthService authService,
            IUserService userService,
            IDashboardService dashboardService,
            IPatientService patientService,
            IMeasurementService measurementService,
            IVisitService visitService)
        {
            Auth = authService;
            User = userService;
            Dashboard = dashboardService;
            Patient = patientService;
            Measurement = measurementService;
            Visit = visitService;
        }


        public IAuthService Auth { get; }
        public IUserService User { get; }
        public IDashboardService Dashboard { get; }
        public IPatientService Patient { get; }
        public IMeasurementService Measurement { get; }
        public IVisitService Visit { get; }
    }
}
