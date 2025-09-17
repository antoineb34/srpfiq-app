using AutoMapper;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.ChangeStatusRequest;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles.Requests
{
    public class RequestProfile : Profile
    {
        public RequestProfile()
        {
            CreateMap<Request, RequestDTO>()
            // LastMeeting = dernier EventDate ou null
            .ForMember(dto => dto.LastMeeting,
                opt => opt.MapFrom(r => r.Meetings
                    .OrderByDescending(m => m.EventDate)
                    .Select(m => (DateTime?)m.EventDate)
                    .FirstOrDefault()))
            // BirthDate = premier MaternalExperience.BirthDate ou null
            .ForMember(dto => dto.BirthDate,
                opt => opt.MapFrom(r => r.MaternalExperiences
                    .Select(m => m.BirthDate)
                    .FirstOrDefault()))
            // IdStatus = premier QuestionnaireAnswer.IdStatus ou null
            .ForMember(dto => dto.IdStatus,
                opt => opt.MapFrom(r => r.QuestionnaireAnswers
                    .Select(q => (int?)q.IdStatus)
                    .FirstOrDefault()));
        
            CreateMap<RequestDTO, Request>();

            CreateMap<ChangeStatusRequestDTO, Request>(); 
            CreateMap<Request, ChangeStatusRequestDTO>();
        }
    }
}