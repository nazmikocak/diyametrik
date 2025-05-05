using Hospital.Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Services.Concrete
{
    public class DiabetesService
    {
        private readonly IRepositoryManager _repository;


        public DiabetesService(IRepositoryManager repository)
        {
            _repository = repository;
        }


        public async Task GetDashboardDataAsync()
        {
            // TODO: Veri gelmediğinde hata fırlatıalcak.

            var generalStatistics = await _repository.Diabetes.GetGeneralStatisticsAsync();
        }
    }
}
