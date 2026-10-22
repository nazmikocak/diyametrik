using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Service.Abstract;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Diyametrik.Web.Controllers
{
    /// <summary>
    /// Opens and closes the session of a manager.
    /// </summary>
    [AllowAnonymous]
    [Route("")]
    public sealed class AuthController : BaseController
    {
        private readonly IServiceManager _service;


        public AuthController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("giris")]
        public IActionResult LogIn([FromQuery] string? returnUrl)
        {
            if (User.Identity?.IsAuthenticated is true)
            {
                return Redirect("/yonetim");
            }

            return View(new LogInRequestDto { ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : "/yonetim" });
        }


        [HttpPost("giris")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> LogIn([FromBody] LogInRequestDto request, CancellationToken ct)
        {
            var response = await _service.Auth.LogInAsync(request, ct);
            await RefreshUserCookieAsync(response);
            return OkResponse();
        }


        [HttpPost("cikis")]
        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/giris");
        }
    }
}
