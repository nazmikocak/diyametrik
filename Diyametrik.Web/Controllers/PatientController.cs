using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Service.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Diyametrik.Web.Controllers
{
    [Route("hastalar")]
    public sealed class PatientController : BaseController
    {
        private readonly IServiceManager _service;


        public PatientController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("liste")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll([FromQuery] PatientFilterRequestDto request, [FromQuery] MeasurementFilterRequestDto filter, CancellationToken ct)
        {
            var response = await _service.Patient.GetAllAsync(request, filter, ct);
            return OkResponse(response);
        }


        [HttpGet("filtre-sayilari")]
        [AllowAnonymous]
        public async Task<IActionResult> GetFilterCounts([FromQuery] MeasurementFilterRequestDto filter, CancellationToken ct)
        {
            var response = await _service.Patient.GetFilterCountsAsync(filter, ct);
            return OkResponse(response);
        }


        [HttpGet("csv")]
        [AllowAnonymous]
        [EnableRateLimiting("export")]
        public async Task<IActionResult> Export([FromQuery] PatientFilterRequestDto request, [FromQuery] MeasurementFilterRequestDto filter, CancellationToken ct)
        {
            var content = await _service.Patient.ExportAsync(request, filter, ct);
            return File(content, "text/csv", "Hastalar.csv");
        }


        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> Detail([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.Patient.GetByIdAsync(id, ct);
            return View(response);
        }


        [HttpGet("{id:guid}/risk")]
        [AllowAnonymous]
        public async Task<IActionResult> SimulateRisk([FromRoute] Guid id, [FromQuery] RiskSimulationRequestDto request, CancellationToken ct)
        {
            var response = await _service.Patient.SimulateRiskAsync(id, request, ct);
            return OkResponse(response);
        }


        [HttpGet("{id:guid}/yas-grubu")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAgeGroupValues([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.Patient.GetAgeGroupValuesAsync(id, ct);
            return OkResponse(response);
        }


        [HttpGet("/yonetim/hastalar")]
        public IActionResult Management()
        {
            return View();
        }


        [HttpPost("/yonetim/hastalar")]
        public async Task<IActionResult> Create([FromBody] CreatePatientRequestDto request, CancellationToken ct)
        {
            var response = await _service.Patient.CreateAsync(request, ct);
            return CreatedResponse(response, "Hasta eklendi.");
        }


        [HttpPut("/yonetim/hastalar/{id:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdatePatientRequestDto request, CancellationToken ct)
        {
            var response = await _service.Patient.UpdateAsync(id, request, ct);
            return OkResponse(response, "Hasta güncellendi.");
        }


        [HttpDelete("/yonetim/hastalar/{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
        {
            await _service.Patient.DeleteAsync(id, ct);
            return OkResponse("Hasta silindi.");
        }
    }
}
