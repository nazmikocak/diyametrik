using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Service.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diyametrik.Web.Controllers
{
    [Route("")]
    public sealed class MeasurementController : BaseController
    {
        private readonly IServiceManager _service;


        public MeasurementController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("hastalar/{patientId:guid}/olcumler")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll([FromRoute] Guid patientId, CancellationToken ct)
        {
            var response = await _service.Measurement.GetAllAsync(patientId, ct);
            return OkResponse(response);
        }


        [HttpPost("yonetim/hastalar/{patientId:guid}/olcumler")]
        public async Task<IActionResult> Create([FromRoute] Guid patientId, [FromBody] CreateMeasurementRequestDto request, CancellationToken ct)
        {
            var response = await _service.Measurement.CreateAsync(patientId, request, ct);
            return CreatedResponse(response, "Ölçüm eklendi.");
        }


        [HttpDelete("yonetim/hastalar/{patientId:guid}/olcumler/{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid patientId, [FromRoute] Guid id, CancellationToken ct)
        {
            await _service.Measurement.DeleteAsync(patientId, id, ct);
            return OkResponse("Ölçüm silindi.");
        }
    }
}
