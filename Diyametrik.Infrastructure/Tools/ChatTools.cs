using System.ComponentModel;
using System.Globalization;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Enums;
using Diyametrik.Entity.Logs;
using Diyametrik.Infrastructure.Clients;
using Diyametrik.Infrastructure.Utilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace Diyametrik.Infrastructure.Tools
{
    /// <summary>
    /// The tools of the chat agent: reading the data and showing a chart or a stat card.
    /// </summary>
    public sealed class ChatTools
    {
        private const int QueryRowLimit = 200;
        private const int ChartRowLimit = 1000;
        private const int TimeoutErrorNumber = -2;

        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
        private static readonly ChartType[] PanelCharts = [ChartType.GlucoseByAge, ChartType.RiskDistribution, ChartType.GlucoseAndBmi, ChartType.AverageRisk];
        private static readonly ChartType[] PanelStats = [ChartType.PatientCount, ChartType.AverageGlucose, ChartType.AverageBmi, ChartType.AverageBloodPressure];

        private readonly IQueryClient _queryClient;
        private readonly ILogger<ChatTools> _logger;


        public ChatTools(IQueryClient queryClient, ILogger<ChatTools> logger)
        {
            _logger = logger;
            _queryClient = queryClient;
        }


        /// <summary>
        /// Returns the tools for one answer.
        /// </summary>
        /// <param name="onChart">Gets the chart of the answer; the last one counts.</param>
        public IList<AITool> Create(Action<ChatChartResponseDto> onChart)
        {
            return
            [
                AIFunctionFactory.Create(
                    ([Description("One T-SQL SELECT statement that reads ai.patients.")] string query, CancellationToken ct) => RunQueryAsync(query, ct),
                    "run_query",
                    "Reads the data. Returns at most 200 rows, so calculate totals and averages in the query."),

                AIFunctionFactory.Create(
                    ([Description("Bar, Line, Ring, Scatter or Heatmap.")] ChatChartType type,
                     [Description("Short Turkish title, first letters of the words in upper case.")] string title,
                     [Description("Turkish name of the horizontal axis or of the groups.")] string labelName,
                     [Description("Turkish name of the shown value, with its unit.")] string valueName,
                     [Description("Whether the value is a percentage between 0 and 100.")] bool isPercent,
                     [Description("One T-SQL SELECT statement whose columns are, in this order: label and value for Bar, Line and Ring; x and y for Scatter; column label, row label and value for Heatmap.")] string query,
                     CancellationToken ct) => ShowChartAsync(type, title, labelName, valueName, isPercent, query, onChart, ct),
                    "show_chart",
                    "Draws a new chart under the answer from the rows of a query, in the order of the rows. Returns the first rows."),

                AIFunctionFactory.Create(
                    ([Description("Short Turkish title that names the number, first letters of the words in upper case.")] string title,
                     [Description("Short unit such as mg/dL, mmHg or yaş; empty when the title already says it or the value is a percentage.")] string unit,
                     [Description("Whether the value is a percentage between 0 and 100.")] bool isPercent,
                     [Description("One T-SQL SELECT statement that returns one row without rounding. First column: the number. Second column, only for an average or a rate of all patients: the same number for the patients with diabetes.")] string query,
                     CancellationToken ct) => ShowStatAsync(title, unit, isPercent, query, onChart, ct),
                    "show_stat",
                    "Shows one number as a stat card under the answer. Returns the number."),

                AIFunctionFactory.Create(
                    ([Description("The name in the list of the panel charts and stat cards.")] ChartType chart) => ShowPanelChart(chart, onChart),
                    "show_panel_chart",
                    "Leads the visitor to a chart or a stat card that is already on the panel, instead of making it again.")
            ];
        }


        private async Task<object> RunQueryAsync(string query, CancellationToken ct)
        {
            var (result, error) = await ReadAsync(query, QueryRowLimit, false, ct);
            return result is null ? new { error } : result;
        }


        private async Task<object> ShowChartAsync(ChatChartType type, string title, string labelName, string valueName, bool isPercent, string query, Action<ChatChartResponseDto> onChart, CancellationToken ct)
        {
            var (columnCount, rowLimit) = type switch
            {
                ChatChartType.Bar     => (2, 20),
                ChatChartType.Line    => (2, 60),
                ChatChartType.Ring    => (2, 6),
                ChatChartType.Scatter => (2, ChartRowLimit),
                ChatChartType.Heatmap => (3, 100),
                _                     => (0, 0)
            };
            if (columnCount is 0)
            {
                return new { error = "The type must be Bar, Line, Ring, Scatter or Heatmap." };
            }

            var isScatter = type.Equals(ChatChartType.Scatter);
            var (result, error) = await ReadAsync(query, rowLimit, !isScatter, ct);
            if (result is null)
            {
                return new { error };
            }

            if (!result.Columns.Count.Equals(columnCount) || result.Rows.Count is 0 || result.IsTruncated)
            {
                return new { error = $"A {type} chart needs {columnCount} columns and 1 to {rowLimit} rows. The query returned {result.Columns.Count} columns and {(result.IsTruncated ? $"more than {rowLimit}" : result.Rows.Count)} rows." };
            }

            if (result.Rows.Any(row => !IsNumber(row[^1]) || (isScatter && !IsNumber(row[0]))))
            {
                return new { error = "The last column, and for Scatter also the first one, must be a number." };
            }

            List<ChatChartPointResponseDto> points =
            [
                .. result.Rows
                    .Where(row => type.Equals(ChatChartType.Line) || row.All(value => value is not null))
                    .Select(row => new ChatChartPointResponseDto
                    {
                        Label = isScatter ? null : Convert.ToString(row[0], Turkish),
                        Group = type.Equals(ChatChartType.Heatmap) ? Convert.ToString(row[1], Turkish) : null,
                        X     = isScatter ? ToNumber(row[0]) : null,
                        Value = ToNumber(row[^1])
                    })
            ];
            if (points.All(point => point.Value is null))
            {
                return new { error = "The query returned no values." };
            }

            onChart(new ChatChartResponseDto
            {
                Type = type,
                Title = title.Trim(),
                LabelName = labelName.Trim(),
                ValueName = valueName.Trim(),
                IsPercent = isPercent,
                Points = points
            });

            return new { isShown = true, rowCount = points.Count, rows = result.Rows.Take(isScatter ? 5 : 60) };
        }


        private async Task<object> ShowStatAsync(string title, string unit, bool isPercent, string query, Action<ChatChartResponseDto> onChart, CancellationToken ct)
        {
            var (result, error) = await ReadAsync(query, 1, false, ct);
            if (result is null)
            {
                return new { error };
            }

            if (result.Columns.Count is not (1 or 2) || !result.Rows.Count.Equals(1) || result.IsTruncated)
            {
                return new { error = "A stat card needs one row with one or two columns." };
            }

            var row = result.Rows[0];
            if (row[0] is null || !row.All(IsNumber))
            {
                return new { error = "The columns must be numbers and the first one must have a value." };
            }

            onChart(new ChatChartResponseDto
            {
                Type = ChatChartType.Stat,
                Title = title.Trim(),
                Unit = string.IsNullOrWhiteSpace(unit) || isPercent ? null : unit.Trim(),
                IsPercent = isPercent,
                DiabeticValue = row.Count is 2 ? ToNumber(row[1]) : null,
                Points = [new ChatChartPointResponseDto { Value = ToNumber(row[0]) }]
            });

            return new { isShown = true, row };
        }


        private static object ShowPanelChart(ChartType chart, Action<ChatChartResponseDto> onChart)
        {
            var isStat = PanelStats.Contains(chart);
            if (!isStat && !PanelCharts.Contains(chart))
            {
                return new { error = $"The panel has only these: {string.Join(", ", PanelCharts.Concat(PanelStats))}." };
            }

            onChart(new ChatChartResponseDto { Type = isStat ? ChatChartType.PanelStat : ChatChartType.Panel, PanelChart = chart });
            return new { isShown = true };
        }


        private async Task<(QueryResultResponseDto? Result, string? Error)> ReadAsync(string query, int rowLimit, bool isSortRequired, CancellationToken ct)
        {
            var error = QueryValidator.Validate(query, isSortRequired);
            if (error is not null)
            {
                return (null, error);
            }

            try
            {
                return (await _queryClient.RunAsync(query, rowLimit, ct), null);
            }
            catch (SqlException ex) when (!ct.IsCancellationRequested)
            {
                // The exception is not logged: its text can repeat parts of the query that the model wrote.
                _logger.QueryFailed(ex.Number);
                return (null, ex.Number.Equals(TimeoutErrorNumber) ? "The query took too long. Write a simpler one." : $"The query failed: {ex.Message}");
            }
        }


        private static bool IsNumber(object? value)
        {
            return value is null or byte or short or int or long or decimal or double or float;
        }


        private static decimal? ToNumber(object? value)
        {
            return value is null ? null : Math.Round(Convert.ToDecimal(value, CultureInfo.InvariantCulture), 3);
        }
    }
}
