using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Enums;

namespace Diyametrik.Service.Utilities
{
    /// <summary>
    /// Writes charts as JSON, for the database and for the comment agent.
    /// </summary>
    public static class ChartSerializer
    {
        private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() }
        };


        public static string Serialize(object data)
        {
            return JsonSerializer.Serialize(data, Options);
        }


        public static ChatChartResponseDto? Deserialize(string? chart)
        {
            return chart is null ? null : JsonSerializer.Deserialize<ChatChartResponseDto>(chart, Options);
        }


        public static ChatChartType? ReadType(string? chart)
        {
            return Deserialize(chart)?.Type;
        }
    }
}
