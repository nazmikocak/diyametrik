using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Logs;
using Diyametrik.Repository.Abstract;
using Diyametrik.Service.Abstract;
using Diyametrik.Service.Utilities;
using Microsoft.Extensions.Logging;

namespace Diyametrik.Service.Concrete
{
    public sealed class DashboardService : IDashboardService
    {
        private const int DayCount = 14;
        private const int PageCount = 6;

        private readonly IRepositoryManager _repository;
        private readonly ILogger<DashboardService> _logger;


        public DashboardService(IRepositoryManager repository, ILogger<DashboardService> logger)
        {
            _logger = logger;
            _repository = repository;
        }


        /// <inheritdoc />
        public async Task<DashboardResponseDto> GetAsync(MeasurementFilterRequestDto request, CancellationToken ct = default)
        {
            bool? hasDiabetes = bool.TryParse(request.HasDiabetes, out var value) ? value : null;

            var summary = await _repository.Measurement.GetSummaryAsync(
                request.AgeGroups, request.BmiGroups, request.GlucoseGroups, request.PregnancyGroups, request.RiskLevels, hasDiabetes, ct);
            var risks = await _repository.Measurement.GetRiskDistributionAsync(
                request.AgeGroups, request.BmiGroups, request.GlucoseGroups, request.PregnancyGroups, request.RiskLevels, hasDiabetes, ct);
            var ages = await _repository.Measurement.GetGlucoseByAgeAsync(
                request.AgeGroups, request.BmiGroups, request.GlucoseGroups, request.PregnancyGroups, request.RiskLevels, hasDiabetes, ct);
            var points = await _repository.Measurement.GetGlucoseBmiPointsAsync(
                request.AgeGroups, request.BmiGroups, request.GlucoseGroups, request.PregnancyGroups, request.RiskLevels, hasDiabetes, ct);
            var counts = await _repository.Measurement.GetFilterCountsAsync(
                request.AgeGroups, request.BmiGroups, request.GlucoseGroups, request.PregnancyGroups, request.RiskLevels, hasDiabetes, ct);

            _logger.DashboardRead();
            return new DashboardResponseDto
            {
                Summary = summary!,
                RiskDistribution = risks ?? [],
                GlucoseByAge = ages ?? [],
                GlucoseBmiPoints = points ?? [],
                FilterCounts = counts ?? []
            };
        }


        /// <inheritdoc />
        public async Task<ComparisonResponseDto> CompareAsync(ComparisonRequestDto request, CancellationToken ct = default)
        {
            var groups = new List<ComparisonGroupResponseDto>();
            foreach (var filter in new[] { request.First, request.Second })
            {
                bool? hasDiabetes = bool.TryParse(filter.HasDiabetes, out var value) ? value : null;

                var summary = await _repository.Measurement.GetSummaryAsync(
                    filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes, ct);
                var risks = await _repository.Measurement.GetRiskDistributionAsync(
                    filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes, ct);
                var glucoses = await _repository.Measurement.GetGlucoseDistributionAsync(
                    filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes, ct);
                var counts = await _repository.Measurement.GetFilterCountsAsync(
                    filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes, ct);

                groups.Add(new ComparisonGroupResponseDto
                {
                    Summary = summary!,
                    RiskDistribution = risks ?? [],
                    GlucoseDistribution = glucoses ?? [],
                    FilterCounts = counts ?? []
                });
            }

            _logger.ComparisonRead();
            return new ComparisonResponseDto { First = groups[0], Second = groups[1] };
        }


        /// <inheritdoc />
        public async Task<ManagementResponseDto> GetManagementAsync(CancellationToken ct = default)
        {
            var today = TurkeyTimeConverter.FromUtc(DateTime.UtcNow).Date;
            var firstDay = today.AddDays(1 - DayCount);
            var start = TurkeyTimeConverter.ToUtc(firstDay);

            var summary = await _repository.Visit.GetSummaryAsync(TurkeyTimeConverter.ToUtc(today), ct);
            var days = await _repository.Visit.GetVisitorsByDayAsync(DateOnly.FromDateTime(firstDay), start, DayCount, ct);
            var pages = await _repository.Visit.GetVisitsByPageAsync(start, PageCount, ct);

            _logger.ManagementSummaryRead();
            return new ManagementResponseDto
            {
                Summary = summary!,
                VisitorsByDay = days ?? [],
                VisitsByPage = pages ?? []
            };
        }
    }
}
