using Hospital.Entities.DTOs.Dashboard;
using Hospital.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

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
            var data = await _serviceManager.Diabetes.GetDashboardDataAsync(null);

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


        [HttpPost]
        public async Task<IActionResult> Filter([FromBody] DashboardFilters? filters)
        {
            try
            {
                var data = await _serviceManager.Diabetes.GetDashboardDataAsync(filters);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Veri alınırken bir hata oluştu.", details = ex.Message });
            }
        }
    }
}