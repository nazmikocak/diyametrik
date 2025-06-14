using Hospital.Entities.DTOs.Dashboard;
using Hospital.Entities.Models;

namespace Hospital.Repositories.Contracts
{
    public interface IDiabetesRepository : IRepositoryBase<Diabetes>
    {
        Task<Diabetes?> GetDiabetesByIdAsync(int id);

        Task CreateDiabetesAsync(Diabetes diabetes);

        Task UpdateDiabetesAsync(Diabetes diabetes);

        Task DeleteDiabetesAsync(Diabetes diabetes);

        Task<Diabetes?> GetDiabetesByPatientIdAsync(int patientId);

        Task<GeneralStatistics?> GetGeneralStatisticsAsync(DashboardFilters? filters = null);

        Task<IEnumerable<RiskSegmentation?>> GetRiskSegmentationAsync(DashboardFilters? filters = null);

        Task<IEnumerable<BmiDistribution?>> GetBmiDistributionAsync(DashboardFilters? filters = null);

        Task<IEnumerable<BloodPressureByAge?>> GetBloodPressureByAgeAsync(DashboardFilters? filters = null);

        Task<IEnumerable<AvgGlucoseByAge?>> GetAverageGlucoseByAgeAsync(DashboardFilters? filters = null);

        Task<IEnumerable<BloodPressureByAgeAndBmi?>> GetBloodPressureByAgeAndBmiAsync(DashboardFilters? filters = null);

        Task<RiskTarget?> GetRiskTargetAsync(DashboardFilters? filters = null);

        Task<IEnumerable<GlucoseBmiRiskTarget?>> GetGlucoseBmiRiskTargetAsync(DashboardFilters? filters = null);

        Task<PregnancyRange?> GetPregnancyRangeAsync();
    }
}