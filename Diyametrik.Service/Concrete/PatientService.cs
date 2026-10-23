using System.Globalization;
using AutoMapper;
using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Enums;
using Diyametrik.Entity.Models;
using Diyametrik.Repository.Abstract;
using Diyametrik.Service.Abstract;
using Diyametrik.Service.Exceptions;
using Diyametrik.Service.Exceptions.Types;
using Diyametrik.Service.Utilities;
using Microsoft.Data.SqlClient;

namespace Diyametrik.Service.Concrete
{
    public sealed class PatientService : IPatientService
    {
        private const int SimilarPatientCount = 4;

        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;


        public PatientService(IRepositoryManager repository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<PatientResponseDto>> GetAllAsync(PatientFilterRequestDto request, MeasurementFilterRequestDto filter, CancellationToken ct = default)
        {
            // "true,false" is not a bool: both answers together filter nothing.
            bool? hasDiabetes = bool.TryParse(filter.HasDiabetes, out var value) ? value : null;

            var patients = await _repository.Patient.GetAllAsync(
                filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes,
                request.Search?.Trim(), request.Sort, request.Direction, (request.Page - 1) * request.PageSize, request.PageSize, ct)
                ?? [];
            var totalCount = await _repository.Patient.GetCountAsync(
                filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes, request.Search?.Trim(), ct);

            return new PaginationResponseDto<PatientResponseDto>
            {
                Items = _mapper.Map<IReadOnlyList<PatientResponseDto>>(patients),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = totalCount }
            };
        }


        /// <inheritdoc />
        public async Task<byte[]> ExportAsync(PatientFilterRequestDto request, MeasurementFilterRequestDto filter, CancellationToken ct = default)
        {
            // "true,false" is not a bool: both answers together filter nothing.
            bool? hasDiabetes = bool.TryParse(filter.HasDiabetes, out var value) ? value : null;

            var patients = await _repository.Patient.GetAllAsync(
                filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes,
                request.Search?.Trim(), request.Sort, request.Direction, 0, int.MaxValue, ct)
                ?? [];

            var culture = CultureInfo.GetCultureInfo("tr-TR");
            var rows = new List<string[]>
            {
                new[]
                {
                    "Ad", "Soyad", "Yaş", "Gebelik Sayısı", "Glikoz (mg/dL)", "Tansiyon (mmHg)", "Deri Kalınlığı (mm)", "İnsülin",
                    "Vücut Kitle İndeksi", "Soygeçmiş", "Risk (%)", "Risk Grubu", "Diyabet"
                }
            };
            foreach (var patient in patients)
            {
                var measurement = patient.LatestMeasurement!;
                rows.Add(
                [
                    patient.FirstName,
                    patient.LastName,
                    measurement.Age!.Value.ToString(culture),
                    measurement.Pregnancies.ToString(culture),
                    measurement.Glucose?.ToString(culture) ?? string.Empty,
                    measurement.BloodPressure?.ToString(culture) ?? string.Empty,
                    measurement.SkinThickness?.ToString(culture) ?? string.Empty,
                    measurement.Insulin?.ToString(culture) ?? string.Empty,
                    measurement.Bmi?.ToString("0.0", culture) ?? string.Empty,
                    measurement.Pedigree.ToString("0.000", culture),
                    (measurement.RiskScore!.Value * 100).ToString("0.0", culture),
                    measurement.RiskLevel switch
                    {
                        RiskLevel.Low => "Düşük",
                        RiskLevel.Medium => "Orta",
                        _ => "Yüksek"
                    },
                    measurement.HasDiabetes ? "Var" : "Yok"
                ]);
            }

            return CsvWriter.Write(rows);
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<FilterCountResponseDto>> GetFilterCountsAsync(MeasurementFilterRequestDto filter, CancellationToken ct = default)
        {
            // "true,false" is not a bool: both answers together filter nothing.
            bool? hasDiabetes = bool.TryParse(filter.HasDiabetes, out var value) ? value : null;

            return await _repository.Measurement.GetFilterCountsAsync(
                filter.AgeGroups, filter.BmiGroups, filter.GlucoseGroups, filter.PregnancyGroups, filter.RiskLevels, hasDiabetes, ct)
                ?? [];
        }


        /// <inheritdoc />
        public async Task<PatientDetailResponseDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var patient = await _repository.Patient.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Aradığınız hasta bulunamadı.", ErrorCodes.PatientNotFound);
            var measurements = await _repository.Measurement.GetAllByPatientIdAsync(id, ct)
                ?? [];
            var risk = await _repository.Measurement.GetRiskSimulationAsync(id, null, null, null, ct);
            var similarPatients = await _repository.Patient.GetAllSimilarAsync(id, SimilarPatientCount, ct)
                ?? [];

            return new PatientDetailResponseDto
            {
                Patient = _mapper.Map<PatientResponseDto>(patient),
                MeasurementCount = measurements.Count,
                Risk = risk!,
                SimilarPatients = _mapper.Map<IReadOnlyList<PatientResponseDto>>(similarPatients)
            };
        }


        /// <inheritdoc />
        public async Task<RiskSimulationResponseDto> SimulateRiskAsync(Guid id, RiskSimulationRequestDto request, CancellationToken ct = default)
            => await _repository.Measurement.GetRiskSimulationAsync(id, request.Glucose, request.Bmi, request.Age, ct)
                ?? throw new NotFoundException("Aradığınız hasta bulunamadı.", ErrorCodes.PatientNotFound);


        /// <inheritdoc />
        public async Task<IReadOnlyList<AgeGroupValueResponseDto>> GetAgeGroupValuesAsync(Guid id, CancellationToken ct = default)
            => await _repository.Measurement.GetAgeGroupValuesAsync(id, ct)
                ?? [];


        /// <inheritdoc />
        public async Task<PatientResponseDto> CreateAsync(CreatePatientRequestDto request, CancellationToken ct = default)
        {
            MeasurementDateValidator.EnsureValid(request.BirthDate!.Value, request.MeasuredOn!.Value);

            var patient = new Patient
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                BirthDate = request.BirthDate.Value
            };
            var measurement = new Measurement
            {
                Id = Guid.NewGuid(),
                PatientId = patient.Id,
                MeasuredOn = request.MeasuredOn.Value,
                Pregnancies = request.Pregnancies!.Value,
                Glucose = request.Glucose,
                BloodPressure = request.BloodPressure,
                SkinThickness = request.SkinThickness,
                Insulin = request.Insulin,
                Bmi = request.Bmi,
                Pedigree = request.Pedigree!.Value,
                HasDiabetes = request.HasDiabetes
            };

            await _unitOfWork.BeginAsync(ct);
            try
            {
                patient = await _repository.Patient.CreateAsync(patient, _unitOfWork, ct);
                patient.LatestMeasurement = await _repository.Measurement.CreateAsync(measurement, _unitOfWork, ct);
                await _repository.ChartComment.DeleteAllAsync(_unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            return _mapper.Map<PatientResponseDto>(patient);
        }


        /// <inheritdoc />
        public async Task<PatientResponseDto> UpdateAsync(Guid id, UpdatePatientRequestDto request, CancellationToken ct = default)
        {
            var measurements = await _repository.Measurement.GetAllByPatientIdAsync(id, ct)
                ?? throw new NotFoundException("Aradığınız hasta bulunamadı.", ErrorCodes.PatientNotFound);

            // The new birth date has to fit the older measurements too.
            var measurement = measurements[^1];
            MeasurementDateValidator.EnsureValid(request.BirthDate!.Value, request.MeasuredOn!.Value);
            foreach (var older in measurements.SkipLast(1))
            {
                MeasurementDateValidator.EnsureValid(request.BirthDate.Value, older.MeasuredOn);
            }

            var patient = new Patient
            {
                Id = id,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                BirthDate = request.BirthDate.Value
            };
            measurement.MeasuredOn = request.MeasuredOn.Value;
            measurement.Pregnancies = request.Pregnancies!.Value;
            measurement.Glucose = request.Glucose;
            measurement.BloodPressure = request.BloodPressure;
            measurement.SkinThickness = request.SkinThickness;
            measurement.Insulin = request.Insulin;
            measurement.Bmi = request.Bmi;
            measurement.Pedigree = request.Pedigree!.Value;
            measurement.HasDiabetes = request.HasDiabetes;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.Patient.UpdateAsync(patient, _unitOfWork, ct);
                await _repository.Measurement.UpdateAsync(measurement, _unitOfWork, ct);
                await _repository.ChartComment.DeleteAllAsync(_unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_measurements_patient_id_measured_on"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Hastanın bu tarihte bir ölçümü zaten var.", ErrorCodes.MeasurementDateInUse);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            // A new day can make another measurement the latest one.
            patient = await _repository.Patient.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Aradığınız hasta bulunamadı.", ErrorCodes.PatientNotFound);
            return _mapper.Map<PatientResponseDto>(patient);
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            _ = await _repository.Patient.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Aradığınız hasta bulunamadı.", ErrorCodes.PatientNotFound);

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.Patient.DeleteAsync(id, _unitOfWork, ct);
                await _repository.ChartComment.DeleteAllAsync(_unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }
        }
    }
}
