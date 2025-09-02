using AutoMapper;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles.Requests
{
    public class RequestProfile : Profile
    {
        public RequestProfile()
        {
            CreateMap<Request, RequestDTO>()
                .ForMember(dest => dest.Meetings, opt => opt.MapFrom(src => src.Meetings))
                .ForMember(dest => dest.MaternalExperiences, opt => opt.MapFrom(src => src.MaternalExperiences))
                .ForMember(dest => dest.QuestionnaireAnswers, opt => opt.MapFrom(src => src.QuestionnaireAnswers))
                .ForMember(dest => dest.LastMeeting, opt => opt.Ignore()); // Ignoré car calculé manuellement
            CreateMap<RequestDTO, Request>();
        }
    }
}