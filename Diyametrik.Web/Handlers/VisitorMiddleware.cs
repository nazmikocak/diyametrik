using System.Net.Mime;
using Diyametrik.Entity.Enums;
using Diyametrik.Entity.Logs;
using Diyametrik.Infrastructure.Security;
using Diyametrik.Service.Abstract;
using Diyametrik.Service.Utilities;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace Diyametrik.Web.Handlers
{
    /// <summary>
    /// Recognizes the visitor for the controllers and records every page that they open. Management pages, managers, search
    /// engines and failed pages are not visits.
    /// </summary>
    public sealed class VisitorMiddleware
    {
        public const string VisitorHashKey = "VisitorHash";

        private const int MaximumPathLength = 200;
        private const int MaximumHostLength = 100;

        private const string BrowserPrefix = "Mozilla/";

        private static readonly string[] HiddenPaths = ["/yonetim", "/giris", "/tasarim", "/hata"];
        private static readonly string[] Robots = ["bot", "crawl", "spider", "slurp", "headless", "lighthouse", "preview", "facebookexternalhit"];

        private readonly RequestDelegate _next;
        private readonly IVisitorHasher _visitorHasher;
        private readonly ILogger<VisitorMiddleware> _logger;


        public VisitorMiddleware(RequestDelegate next, IVisitorHasher visitorHasher, ILogger<VisitorMiddleware> logger)
        {
            _logger = logger;
            _next = next;
            _visitorHasher = visitorHasher;
        }


        public async Task InvokeAsync(HttpContext context, IServiceManager service)
        {
            var userAgent = context.Request.Headers.UserAgent.ToString();
            var day = DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(DateTime.UtcNow));
            var hash = _visitorHasher.Hash(context.Connection.RemoteIpAddress?.ToString() ?? string.Empty, userAgent, day);
            context.Items[VisitorHashKey] = hash;

            await _next(context);

            if (!IsVisit(context, userAgent))
            {
                return;
            }

            var path = context.Request.Path.Value!.ToLowerInvariant();
            path = path.Length > 1 ? path.TrimEnd('/') : path;

            try
            {
                await service.Visit.CreateAsync(hash, path[..Math.Min(path.Length, MaximumPathLength)], GetReferrerHost(context.Request), GetDevice(userAgent), CancellationToken.None);
            }
            catch (Exception ex)
            {
                // The page has already been sent; a visit that is not counted must not break it.
                _logger.VisitSaveFailed(ex, path);
            }
        }


        private static bool IsVisit(HttpContext context, string userAgent)
        {
            return HttpMethods.IsGet(context.Request.Method)
                && context.Response.StatusCode is StatusCodes.Status200OK
                && context.Response.ContentType?.StartsWith(MediaTypeNames.Text.Html, StringComparison.OrdinalIgnoreCase) is true
                && context.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>() is not null
                && context.User.Identity?.IsAuthenticated is not true
                && !HiddenPaths.Any(path => context.Request.Path.StartsWithSegments(path, StringComparison.OrdinalIgnoreCase))
                && userAgent.StartsWith(BrowserPrefix, StringComparison.Ordinal)
                && !Robots.Any(name => userAgent.Contains(name, StringComparison.OrdinalIgnoreCase));
        }


        private static string? GetReferrerHost(HttpRequest request)
        {
            var isKnown = Uri.TryCreate(request.Headers.Referer.ToString(), UriKind.Absolute, out var referrer);
            if (!isKnown || referrer!.Host.Length is 0 or > MaximumHostLength || referrer.Host.Equals(request.Host.Host, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return referrer.Host.ToLowerInvariant();
        }


        private static DeviceType GetDevice(string userAgent)
        {
            var isPhone = userAgent.Contains("Mobi", StringComparison.OrdinalIgnoreCase);
            if (userAgent.Contains("iPad", StringComparison.OrdinalIgnoreCase)
                || userAgent.Contains("Tablet", StringComparison.OrdinalIgnoreCase)
                || (userAgent.Contains("Android", StringComparison.OrdinalIgnoreCase) && !isPhone))
            {
                return DeviceType.Tablet;
            }

            return isPhone ? DeviceType.Mobile : DeviceType.Desktop;
        }
    }
}
