using Hospital.Repositories.Contracts;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Hospital.Presentations.Controllers
{
    public class DiabetesController : Controller
    {
        private readonly IRepositoryManager _repositoryManager;

        public DiabetesController(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var data = await _repositoryManager.Diabetes.GetGeneralStatisticsAsync();

            return View(data);
        }


        public IActionResult Create() 
        {
            return View();
        }


        public IActionResult Update() 
        {
            return View();
        }


        public IActionResult Delete() 
        {
            return View();
        }
    }
}
