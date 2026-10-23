using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.Enums;
using Diyametrik.Service.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diyametrik.Web.Controllers
{
    /// <summary>
    /// The accounts of the managers; only the super admin opens them.
    /// </summary>
    [Authorize(Roles = nameof(UserRole.SuperAdmin))]
    [Route("yonetim/yoneticiler")]
    public sealed class UserController : BaseController
    {
        private readonly IServiceManager _service;


        public UserController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("liste")]
        public async Task<IActionResult> GetAll([FromQuery] UserFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.User.GetAllAsync(request, ct);
            return OkResponse(response);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequestDto request, CancellationToken ct)
        {
            var response = await _service.User.CreateAsync(request, ct);
            return CreatedResponse(response, "Yönetici eklendi.");
        }


        [HttpPut("{id:guid}/sifre")]
        public async Task<IActionResult> UpdatePassword([FromRoute] Guid id, [FromBody] UpdateUserPasswordRequestDto request, CancellationToken ct)
        {
            var response = await _service.User.UpdatePasswordAsync(id, request, ct);

            // The new password ends every session of the account, also the one that has changed it.
            if (id.Equals(UserId))
            {
                var session = await _service.Auth.GetSessionAsync(id, ct);
                await RefreshUserCookieAsync(session!);
            }

            return OkResponse(response, "Şifre yenilendi.");
        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
        {
            await _service.User.DeleteAsync(id, ct);
            return OkResponse("Yönetici silindi.");
        }
    }
}
