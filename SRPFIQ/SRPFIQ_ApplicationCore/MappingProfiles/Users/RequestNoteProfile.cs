using AutoMapper;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class RequestNoteProfile : Profile
    {
        public RequestNoteProfile() 
        {
            CreateMap<RequestNote, RequestNoteDTO>();
            CreateMap<RequestNoteDTO, RequestNote>();
        }
    }
}
