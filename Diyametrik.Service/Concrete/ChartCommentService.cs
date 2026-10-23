using AutoMapper;
using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Enums;
using Diyametrik.Entity.Models;
using Diyametrik.Infrastructure.Clients;
using Diyametrik.Repository.Abstract;
using Diyametrik.Service.Abstract;
using Diyametrik.Service.Exceptions;
using Diyametrik.Service.Exceptions.Types;
using Diyametrik.Service.Utilities;
using Microsoft.Data.SqlClient;

namespace Diyametrik.Service.Concrete
{
    public sealed class ChartCommentService : IChartCommentService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILlmClient _llmClient;
        private readonly IMapper _mapper;


        public ChartCommentService(IRepositoryManager repository, IUnitOfWork unitOfWork, ILlmClient llmClient, IMapper mapper)
        {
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
                return _mapper.Map<ChartCommentResponseDto>(chartComment);
            }

            // Read the same data that the chart shows, without names.
            var groups = new List<object?>();
            foreach (var filter in isPatientChart ? [] : isComparison ? new[] { request.First, request.Second } : [request.First])
            {
                // "true,false" is not a bool: both answers together filter nothing.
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
                ChartType.PatientHistory => _mapper.Map<IReadOnlyList<MeasurementResponseDto>>(await _repository.Measurement.GetAllByPatientIdAsync(patientId!.Value, ct) ?? []),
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
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_chart_comments_chart_type_filter_key_patient_id"))
            {
                // Another visitor asked for the same comment at the same time and theirs was saved first; both are right.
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
