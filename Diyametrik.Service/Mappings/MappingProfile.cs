using AutoMapper;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Models;

namespace Diyametrik.Service.Mappings
{
    /// <summary>
    /// Maps the entities to the response DTOs.
    /// </summary>
    public sealed class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Patient, PatientResponseDto>();
            CreateMap<Measurement, MeasurementResponseDto>();
        }
    }
}
