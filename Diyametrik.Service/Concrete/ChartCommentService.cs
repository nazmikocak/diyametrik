using AutoMapper;
using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Enums;
using Diyametrik.Entity.Logs;
using Diyametrik.Entity.Models;
using Diyametrik.Infrastructure.Clients;
using Diyametrik.Repository.Abstract;
using Diyametrik.Service.Abstract;
using Diyametrik.Service.Exceptions;
using Diyametrik.Service.Exceptions.Types;
using Diyametrik.Service.Utilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace Diyametrik.Service.Concrete
{
    public sealed class ChartCommentService : IChartCommentService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILlmClient _llmClient;
        private readonly IMapper _mapper;
        private readonly ILogger<ChartCommentService> _logger;


        public ChartCommentService(IRepositoryManager repository, IUnitOfWork unitOfWork, ILlmClient llmClient, IMapper mapper, ILogger<ChartCommentService> logger)
        {
            _logger = logger;
            _repository = repository;
            _unitOfWork = unitOfWork;
            _llmClient = llmClient;
            _mapper = mapper;
        }


        /// <inheritdoc />
        public async Task<ChartCommentResponseDto> GetOrCreateAsync(ChartCommentRequestDto request, CancellationToken ct = default)
        {
            var chartType = request.ChartType!.Value;
            var isPatientChart = chartType is ChartType.PatientRisk or ChartType.PatientRiskEffects or ChartType.PatientAgeGroup or ChartType.PatientHistory;
            var isComparison = chartType is ChartType.ComparisonAverages or ChartType.ComparisonRisk or ChartType.ComparisonGlucose;
            var isPanelChart = chartType is ChartType.GlucoseByAge or ChartType.RiskDistribution or ChartType.GlucoseAndBmi or ChartType.AverageRisk;

            if (!isPatientChart && !isComparison && !isPanelChart)
            {
                throw new BadRequestException("Bu grafik yorumlanamıyor.", ErrorCodes.ChartWithoutComment);
            }

            Guid? patientId = null;
            if (isPatientChart)
            {
                patientId = request.PatientId
                    ?? throw new NotFoundException("Aradığınız hasta bulunamadı.", ErrorCodes.PatientNotFound);
                _ = await _repository.Patient.GetByIdAsync(patientId.Value, ct)
                    ?? throw new NotFoundException("Aradığınız hasta bulunamadı.", ErrorCodes.PatientNotFound);
            }

            var filterKey = isPatientChart
                ? string.Empty
                : isComparison
                    ? $"{FilterKeyBuilder.Build(request.First)}|{FilterKeyBuilder.Build(request.Second)}"
                    : FilterKeyBuilder.Build(request.First);

            var chartComment = await _repository.ChartComment.GetAsync(chartType.ToString(), filterKey, patientId, ct);
            if (chartComment is not null)
            {
                _logger.ChartCommentRead(chartComment.Id, chartType);
                return _mapper.Map<ChartCommentResponseDto>(chartComment);
            }

            var groups = new List<object?>();
            foreach (var filter in isPatientChart ? [] : isComparison ? new[] { request.First, request.Second } : [request.First])
            {
                bool? hasDiabetes = bool.TryParse(filter.HasDiabetes, out var value) ? value : null;

                groups.Add(chartType switch
                {
                    ChartType.GlucoseByAge => await _repository.Measurement.GetGlucoseByAgeAsync(
                        filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes, ct),
                    ChartType.RiskDistribution => await _repository.Measurement.GetRiskDistributionAsync(
                        filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes, ct),
                    ChartType.GlucoseAndBmi => (await _repository.Measurement.GetGlucoseBmiPointsAsync(
                        filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes, ct))
                        ?.GroupBy(point => point.RiskLevel)
                        .Select(points => new { RiskLevel = points.Key, Points = points.Select(point => new[] { point.Glucose, point.Bmi }) }),
                    ChartType.ComparisonGlucose => await _repository.Measurement.GetGlucoseDistributionAsync(
                        filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes, ct),
                    ChartType.ComparisonRisk => new
                    {
                        Summary = await _repository.Measurement.GetSummaryAsync(
                            filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes, ct),
                        RiskDistribution = await _repository.Measurement.GetRiskDistributionAsync(
                            filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes, ct)
                    },
                    _ => await _repository.Measurement.GetSummaryAsync(
                        filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes, ct)
                });
            }

            object? data = chartType switch
            {
                ChartType.PatientRisk or ChartType.PatientRiskEffects => await _repository.Measurement.GetRiskSimulationAsync(patientId!.Value, null, null, null, ct),
                ChartType.PatientAgeGroup => (await _repository.Measurement.GetAgeGroupValuesAsync(patientId!.Value, ct))?.Where(item => item.IsPatient),
                ChartType.PatientHistory => _mapper.Map<List<MeasurementResponseDto>>(await _repository.Measurement.GetAllByPatientIdAsync(patientId!.Value, ct) ?? []),
                _ when isComparison => new { FirstGroup = groups[0], SecondGroup = groups[1] },
                _ => groups[0]
            };

            string content;
            try
            {
                content = await _llmClient.CommentAsync(chartType.ToString(), ChartSerializer.Serialize(new { data }), ct);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                throw new ServiceUnavailableException("Yapay zeka şu an yanıt veremiyor. Lütfen biraz sonra yeniden deneyin.", ErrorCodes.ServiceUnavailable, ex);
            }

            if (content.Length is 0)
            {
                throw new ServiceUnavailableException("Yapay zeka şu an yanıt veremiyor. Lütfen biraz sonra yeniden deneyin.", ErrorCodes.ServiceUnavailable);
            }

            chartComment = new ChartComment
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
                ChartType = chartType.ToString(),
                FilterKey = filterKey,
                Content = content
            };

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.ChartComment.CreateAsync(chartComment, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
                _logger.ChartCommentCreated(chartComment.Id, chartType);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_chart_comments_chart_type_filter_key_patient_id"))
            {
                _logger.ChartCommentSaveFailed(ex, chartComment.Id);
                await _unitOfWork.RollbackAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            return _mapper.Map<ChartCommentResponseDto>(chartComment);
        }
    }
}
