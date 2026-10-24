using System.Text.Json;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Logs;
using Microsoft.AspNetCore.Mvc;

namespace Diyametrik.Web.Utilities
{
    /// <summary>
    /// Turns the validation errors of a request into the common error response.
    /// </summary>
    public static class ModelStateConverter
    {
        public static IActionResult ToValidationResponse(this ActionContext context, string validationErrorCode)
        {
            var error = new ApiErrorDto
            {
                Code = validationErrorCode,
                Message = "Lütfen işaretli alanları kontrol edin.",
                Details = context.ToErrorDetails()
            };

            // A static class cannot be the type argument of ILogger<T>, so the logger is created by its type.
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(ModelStateConverter));
            logger.RequestValidationFailed(error.Code, error.Details!.Keys);

            return new BadRequestObjectResult(ApiResponseDto<object>.Fail(error, context.HttpContext.GetTraceId()));
        }


        private static Dictionary<string, string[]> ToErrorDetails(this ActionContext context)
        {
            // A value of the wrong type is reported under a JSON path with an English text of the JSON reader. The whole
            // request is then reported as missing too, which says nothing to the user.
            var isUnreadable = context.ModelState.Keys.Any(key => key.StartsWith('$'));
            return context.ModelState
                .Where(entry => entry.Value is { Errors.Count: > 0 } && (!isUnreadable || entry.Key.StartsWith('$')))
                .ToDictionary(
                    entry => ToFieldName(entry.Key),
                    entry => entry.Key.StartsWith('$')
                        ? ["Geçerli bir değer girin."]
                        : entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray());
        }


        private static string ToFieldName(string key)
        {
            var path = key.StartsWith("$.") ? key[2..] : key;

            return string.Join('.', path.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
        }
    }
}
