using AutoMapper;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.CreateRequestNote;
using SRPFIQ_ApplicationCore.DTO.RequestNote;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.DTO.UpdateRequestNote;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles.Requests
{
    public class RequestNoteProfile : Profile
    {
        public RequestNoteProfile() 
        {
            CreateMap<RequestNote, RequestNoteDTO>();
            CreateMap<RequestNoteDTO, RequestNote>();

            CreateMap<RequestNote, CreateRequestNoteDTO>();
            CreateMap<CreateRequestNoteDTO, RequestNote>();

            CreateMap<RequestNote, UpdateRequestNoteDTO>();
            CreateMap<UpdateRequestNoteDTO, RequestNote>();
        }
    }
}
