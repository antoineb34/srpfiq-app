using AutoMapper;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles.Users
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
