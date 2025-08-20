using AutoMapper;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.Meeting;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles.Meeting
{
    public class MeetingsProfile : Profile
    {
        public MeetingsProfile() 
        {
            CreateMap<Meetings, MeetingsDTO>();
            CreateMap<MeetingsDTO, Meetings>();
        }
    }
}
