using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Service.Abstract;
using Diyametrik.Web.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Diyametrik.Web.Controllers
{
    [Route("sohbet")]
    public sealed class ChatMessageController : BaseController
    {
        private readonly IServiceManager _service;


        public ChatMessageController(IServiceManager service)
        {
            _service = service;
        }


        [HttpPost]
        [AllowAnonymous]
        [EnableRateLimiting("ai")]
        public async Task<IResult> Create([FromBody] CreateChatMessageRequestDto request, CancellationToken ct)
        {
            var eventProducer = await _service.ChatMessage.CreateAsync(VisitorHash, request, ct);
            return new EventStreamResult(eventProducer);
        }


        [HttpGet("{id:guid}/grafik")]
        [AllowAnonymous]
        public async Task<IActionResult> GetChart([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.ChatMessage.GetChartAsync(id, ct);
            return OkResponse(response);
        }


        [HttpGet("/yonetim/sorular")]
        public IActionResult Management()
        {
            return View();
        }


        [HttpGet("/yonetim/sorular/liste")]
        public async Task<IActionResult> GetAll([FromQuery] ChatMessageFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.ChatMessage.GetAllAsync(request, ct);
            return OkResponse(response);
        }
    }
}
