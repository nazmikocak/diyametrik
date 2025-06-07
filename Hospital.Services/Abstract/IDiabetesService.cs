using Hospital.Entities.DTOs.Dashboard;

namespace Hospital.Services.Abstract
{
    public interface IDiabetesService
    {
        Task<Dashboard> GetDashboardDataAsync(DashboardFilters? filters = null);
    }
}