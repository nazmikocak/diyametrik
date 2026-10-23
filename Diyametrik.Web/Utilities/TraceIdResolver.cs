using System.Diagnostics;

namespace Diyametrik.Web.Utilities
{
    public static class TraceIdResolver
    {
        public static string GetTraceId(this HttpContext context)
        {
            return Activity.Current?.TraceId.ToHexString() ?? context.TraceIdentifier;
        }
    }
}
