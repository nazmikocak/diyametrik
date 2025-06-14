using Hospital.Entities.DTOs.Dashboard;
using Hospital.Repositories.Contracts;
using Hospital.Services.Abstract;

namespace Hospital.Services.Concrete
{
    public class DiabetesService : IDiabetesService
    {
        private readonly IRepositoryManager _repository;


        public DiabetesService(IRepositoryManager repository)
        {
            _repository = repository;
        }



        public async Task<Dashboard> GetDashboardDataAsync(DashboardFilters? filters = null)
        {
            // TODO: Veri gelmediğinde hata fırlatıalcak.

            var generalStatistics = await _repository.Diabetes.GetGeneralStatisticsAsync(filters) ?? new GeneralStatistics();

            var riskSegmentation = await _repository.Diabetes.GetRiskSegmentationAsync(filters) ?? [];

            var avarageGlucoseByAge = await _repository.Diabetes.GetAverageGlucoseByAgeAsync(filters) ?? [];

            var bmiDistribution = await _repository.Diabetes.GetBmiDistributionAsync(filters) ?? [];

            var diabetesRiskTarget = await _repository.Diabetes.GetRiskTargetAsync(filters) ?? new RiskTarget();

            var bloodPressureByAgeAndBmi = await _repository.Diabetes.GetBloodPressureByAgeAndBmiAsync(filters);

            var bloodPressureByAge = await _repository.Diabetes.GetBloodPressureByAgeAsync(filters) ?? [];

            var glucoseBmiRiskTarget = await _repository.Diabetes.GetGlucoseBmiRiskTargetAsync(filters) ?? [];

            var pregnancyRange = await _repository.Diabetes.GetPregnancyRangeAsync() ?? new PregnancyRange();


            var dashboard = new Dashboard
            {
                GeneralStatistics = generalStatistics,
                RiskSegmentation = riskSegmentation,
                AverageGlucoseByAge = avarageGlucoseByAge,
                BmiDistribution = bmiDistribution,
                RiskTarget = diabetesRiskTarget,
                BloodPressureByAgeAndBmi = bloodPressureByAgeAndBmi,
                BloodPressureByAge = bloodPressureByAge,
                GlucoseBmiRiskTarget = glucoseBmiRiskTarget,
                PregnancyRange = pregnancyRange
            };

            return dashboard;
        }



    }
}