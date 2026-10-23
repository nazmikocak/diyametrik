using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Service.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Diyametrik.Web.Controllers
{
    [Route("grafik-yorumu")]
    public sealed class ChartCommentController : BaseController
    {
        private readonly IServiceManager _service;


        public ChartCommentController(IServiceManager service)
        {
            _service = service;
        }


        [HttpPost]
        [AllowAnonymous]
        [EnableRateLimiting("ai")]
        public async Task<IActionResult> GetOrCreate([FromBody] ChartCommentRequestDto request, CancellationToken ct)
        {
            var response = await _service.ChartComment.GetOrCreateAsync(request, ct);
            return OkResponse(response);
        }
    }
}
