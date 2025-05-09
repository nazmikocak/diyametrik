using Hospital.Repositories.Contracts;
using Hospital.Services.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Hospital.Presentations.Controllers
{
    public class DiabetesController : Controller
    {
        private readonly IServiceManager _serviceManager;

        public DiabetesController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var data = await _serviceManager.Diabetes.GetDashboardDataAsync();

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
