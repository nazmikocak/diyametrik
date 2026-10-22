using AutoMapper;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Models;
using Diyametrik.Service.Utilities;

namespace Diyametrik.Service.Mappings
{
    /// <summary>
    /// Maps the entities to the response DTOs.
    /// </summary>
    public sealed class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserResponseDto>()
                .ForMember(response => response.LastLoginAt, options => options.MapFrom(user => TurkeyTimeConverter.FromUtc(user.LastLoginAt)));
            CreateMap<User, SessionResponseDto>();
            CreateMap<Patient, PatientResponseDto>();
            CreateMap<Measurement, MeasurementResponseDto>();
        }
    }
}
