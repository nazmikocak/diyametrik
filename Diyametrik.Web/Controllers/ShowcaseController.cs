using Diyametrik.Entity.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Diyametrik.Web.Controllers
{
    /// <summary>
    /// The pages that show every shared component. They exist only in the Development environment.
    /// </summary>
    [AllowAnonymous]
    [Route("tasarim")]
    public sealed class ShowcaseController : BaseController
    {
        private readonly IWebHostEnvironment _environment;


        public ShowcaseController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }


        /// <inheritdoc />
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!_environment.IsDevelopment())
            {
                context.Result = NotFound();
            }
        }


        [HttpGet]
        public IActionResult Index()
        {
            return View(new ShowcaseRequestDto());
        }


        [HttpGet("grafikler")]
        public IActionResult Charts()
        {
            return View();
        }


        [HttpPost("kaydet")]
        public IActionResult Save([FromBody] ShowcaseRequestDto request)
        {
            return OkResponse($"{request.FullName} için örnek kayıt alındı.");
        }
    }
}
