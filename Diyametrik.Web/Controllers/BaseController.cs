using System.Security.Claims;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Enums;
using Diyametrik.Web.Utilities;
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


        protected IActionResult OkResponse<T>(T data, string? message = null)
            => Ok(ApiResponseDto<T>.Success(data, HttpContext.GetTraceId(), message));


        protected IActionResult OkResponse<T>(PaginationResponseDto<T> page, string? message = null)
            => Ok(ApiResponseDto<IReadOnlyList<T>>.Success(page.Items, page.Pagination, HttpContext.GetTraceId(), message));


        protected IActionResult OkResponse(string? message = null)
            => Ok(ApiResponseDto<object>.Success(HttpContext.GetTraceId(), message));


        protected IActionResult CreatedResponse<T>(T data, string? message = null)
            => StatusCode(StatusCodes.Status201Created, ApiResponseDto<T>.Success(data, HttpContext.GetTraceId(), message));
    }
}
