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
            CreateMap<ChatMessage, ChatMessageResponseDto>()
                .ForMember(response => response.ChartType, options => options.MapFrom(chatMessage => ChartSerializer.ReadType(chatMessage.Chart)))
                .ForMember(response => response.DurationSeconds, options => options.MapFrom(chatMessage => chatMessage.UpdatedAt == null ? (decimal?)null : (decimal)(chatMessage.UpdatedAt.Value - chatMessage.CreatedAt).TotalSeconds))
                .ForMember(response => response.CreatedAt, options => options.MapFrom(chatMessage => TurkeyTimeConverter.FromUtc(chatMessage.CreatedAt)));
            CreateMap<ChartComment, ChartCommentResponseDto>();
        }
    }
}
