using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Service.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diyametrik.Web.Controllers
{
    [AllowAnonymous]
    [Route("")]
    public sealed class DashboardController : BaseController
    {
        private readonly IServiceManager _service;


        public DashboardController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("panel")]
        public IActionResult Index()
            => View();


        [HttpGet("panel/veri")]
        public async Task<IActionResult> Get([FromQuery] MeasurementFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.Dashboard.GetAsync(request, ct);
            return OkResponse(response);
        }


        [HttpGet("karsilastir")]
        public IActionResult Comparison()
            => View();


        [HttpGet("karsilastir/veri")]
        public async Task<IActionResult> Compare([FromQuery] ComparisonRequestDto request, CancellationToken ct)
        {
            var response = await _service.Dashboard.CompareAsync(request, ct);
            return OkResponse(response);
        }
    }
}
