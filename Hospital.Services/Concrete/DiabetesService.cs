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


        public async Task<Dashboard> GetDashboardDataAsync()
        {
            // TODO: Veri gelmediğinde hata fırlatıalcak.

            var generalStatistics = await _repository.Diabetes.GetGeneralStatisticsAsync();

            var riskSegmentation = await _repository.Diabetes.GetRiskSegmentationAsync();

            var avarageGlucoseByAge = await _repository.Diabetes.GetAverageGlucoseByAgeAsync();

            var bmiDistribution = await _repository.Diabetes.GetBmiDistributionAsync();

            var diabetesRiskTarget = await _repository.Diabetes.GetRiskTargetAsync();

            var bloodPressureByAgeAndBmi = await _repository.Diabetes.GetBloodPressureByAgeAndBmiAsync();

            var bloodPressureByAge = await _repository.Diabetes.GetBloodPressureByAgeAsync();

            var glucoseBmiRiskTarget = await _repository.Diabetes.GetGlucoseBmiRiskTargetAsync();


            var dashboard = new Dashboard
            {
                GeneralStatistics = generalStatistics,
                RiskSegmentation = riskSegmentation,
                AverageGlucoseByAge = avarageGlucoseByAge,
                BmiDistribution = bmiDistribution,
                RiskTarget = diabetesRiskTarget,
                BloodPressureByAgeAndBmi = bloodPressureByAgeAndBmi,
                BloodPressureByAge = bloodPressureByAge,
                GlucoseBmiRiskTarget = glucoseBmiRiskTarget
            };

            return dashboard;
        }
    }
}