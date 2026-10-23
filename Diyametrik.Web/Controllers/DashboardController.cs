using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Service.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diyametrik.Web.Controllers
{
    [Route("")]
    public sealed class DashboardController : BaseController
    {
        private readonly IServiceManager _service;


        public DashboardController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("panel")]
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("panel/veri")]
        [AllowAnonymous]
        public async Task<IActionResult> Get([FromQuery] MeasurementFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.Dashboard.GetAsync(request, ct);
            return OkResponse(response);
        }


        [HttpGet("karsilastir")]
        [AllowAnonymous]
        public IActionResult Comparison()
        {
            return View();
        }


        [HttpGet("karsilastir/veri")]
        [AllowAnonymous]
        public async Task<IActionResult> Compare([FromQuery] ComparisonRequestDto request, CancellationToken ct)
        {
            var response = await _service.Dashboard.CompareAsync(request, ct);
            return OkResponse(response);
        }


        [HttpGet("yonetim")]
        public IActionResult Management()
        {
            return View();
        }


        [HttpGet("yonetim/veri")]
        public async Task<IActionResult> GetManagement(CancellationToken ct)
        {
            var response = await _service.Dashboard.GetManagementAsync(ct);
            return OkResponse(response);
        }
    }
}
