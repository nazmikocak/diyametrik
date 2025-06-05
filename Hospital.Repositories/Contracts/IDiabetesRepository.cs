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

        Task<GeneralStatistics?> GetGeneralStatisticsAsync();

        Task<IEnumerable<RiskSegmentation?>> GetRiskSegmentationAsync();

        Task<IEnumerable<BmiDistribution?>> GetBmiDistributionAsync();

        Task<IEnumerable<BloodPressureByAge?>> GetBloodPressureByAgeAsync();

        Task<IEnumerable<AvgGlucoseByAge?>> GetAverageGlucoseByAgeAsync();

        Task<IEnumerable<BloodPressureByAgeAndBmi?>> GetBloodPressureByAgeAndBmiAsync();

        Task<RiskTarget?> GetRiskTargetAsync();

        Task<IEnumerable<GlucoseBmiRiskTarget?>> GetGlucoseBmiRiskTargetAsync();
    }
}