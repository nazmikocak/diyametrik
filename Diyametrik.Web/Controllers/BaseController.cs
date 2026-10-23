using System.Security.Claims;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Enums;
using Diyametrik.Web.Handlers;
using Diyametrik.Web.Utilities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diyametrik.Web.Controllers
{
    /// <summary>
    /// Base of the controllers that need a signed-in user; gives them the user and the JSON response shapes.
    /// </summary>
    [ApiController]
    [Authorize]
    public abstract class BaseController : Controller
    {
        protected Guid UserId
            => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);


        protected UserRole UserRole
            => Enum.Parse<UserRole>(User.FindFirstValue(ClaimTypes.Role)!);


        protected string VisitorHash
            => (string)HttpContext.Items[VisitorMiddleware.VisitorHashKey]!;


        protected IActionResult OkResponse<T>(T data, string? message = null)
        {
            return Ok(ApiResponseDto<T>.Success(data, HttpContext.GetTraceId(), message));
        }


        protected IActionResult OkResponse<T>(PaginationResponseDto<T> page, string? message = null)
        {
            return Ok(ApiResponseDto<List<T>>.Success(page.Items, page.Pagination, HttpContext.GetTraceId(), message));
        }


        protected IActionResult OkResponse(string? message = null)
        {
            return Ok(ApiResponseDto<object>.Success(HttpContext.GetTraceId(), message));
        }


        protected IActionResult CreatedResponse<T>(T data, string? message = null)
        {
            return StatusCode(StatusCodes.Status201Created, ApiResponseDto<T>.Success(data, HttpContext.GetTraceId(), message));
        }


        /// <summary>
        /// Writes the session cookie; its version ends the session when the account changes.
        /// </summary>
        protected async Task RefreshUserCookieAsync(SessionResponseDto session)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, session.Id.ToString()),
                new(ClaimTypes.Name, $"{session.FirstName} {session.LastName}"),
                new(ClaimTypes.Role, session.Role.ToString())
            };
            if (session.UpdatedAt is not null)
            {
                claims.Add(new Claim(ClaimTypes.Version, session.UpdatedAt.Value.ToString("O")));
            }

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
                new AuthenticationProperties { IsPersistent = true });
        }
    }
}
