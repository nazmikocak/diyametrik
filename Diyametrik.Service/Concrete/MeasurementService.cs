using AutoMapper;
using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Models;
using Diyametrik.Repository.Abstract;
using Diyametrik.Service.Abstract;
using Diyametrik.Service.Exceptions;
using Diyametrik.Service.Exceptions.Types;
using Diyametrik.Service.Utilities;
using Microsoft.Data.SqlClient;

namespace Diyametrik.Service.Concrete
{
    public sealed class MeasurementService : IMeasurementService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;


        public MeasurementService(IRepositoryManager repository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<MeasurementResponseDto>> GetAllAsync(Guid patientId, CancellationToken ct = default)
        {
            var measurements = await _repository.Measurement.GetAllByPatientIdAsync(patientId, ct)
                ?? throw new NotFoundException("Aradığınız hasta bulunamadı.", ErrorCodes.PatientNotFound);

            return _mapper.Map<IReadOnlyList<MeasurementResponseDto>>(measurements);
        }


        /// <inheritdoc />
        public async Task<MeasurementResponseDto> CreateAsync(Guid patientId, CreateMeasurementRequestDto request, CancellationToken ct = default)
        {
            var patient = await _repository.Patient.GetByIdAsync(patientId, ct)
                ?? throw new NotFoundException("Aradığınız hasta bulunamadı.", ErrorCodes.PatientNotFound);
            MeasurementDateValidator.EnsureValid(patient.BirthDate, request.MeasuredOn!.Value);

            var measurement = new Measurement
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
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
                measurement = await _repository.Measurement.CreateAsync(measurement, _unitOfWork, ct);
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

            return _mapper.Map<MeasurementResponseDto>(measurement);
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid patientId, Guid id, CancellationToken ct = default)
        {
            var measurements = await _repository.Measurement.GetAllByPatientIdAsync(patientId, ct)
                ?? throw new NotFoundException("Aradığınız hasta bulunamadı.", ErrorCodes.PatientNotFound);
            if (!measurements.Any(measurement => measurement.Id.Equals(id)))
            {
                throw new NotFoundException("Ölçüm bulunamadı.", ErrorCodes.MeasurementNotFound);
            }

            if (measurements.Count is 1)
            {
                throw new ConflictException("Hastanın tek ölçümü silinemez. Dilerseniz hastayı silin.", ErrorCodes.LastMeasurement);
            }

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.Measurement.DeleteAsync(id, _unitOfWork, ct);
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
