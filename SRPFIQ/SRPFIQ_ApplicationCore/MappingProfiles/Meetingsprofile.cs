using AutoMapper;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.CreateMeetingsDTO;
using SRPFIQ_ApplicationCore.DTO.MeetingStats;
using SRPFIQ_ApplicationCore.DTO.UpdateMeetingsDTO;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class Meetingsprofile : Profile
    {
        public Meetingsprofile()
        {
            CreateMap<Meetings, MeetingsDTO>();
            CreateMap<MeetingsDTO, Meetings>(); 
            
            CreateMap<Meetings, CreateMeetingsDTO>();
            CreateMap<CreateMeetingsDTO, Meetings>();

            CreateMap<Meetings, UpdateMeetingsDTO>();
            CreateMap<UpdateMeetingsDTO, Meetings>();

            CreateMap<MeetingsStats, MeetingsStatsDTO>();
            CreateMap<MeetingsStatsDTO, MeetingsStats>();
        }
    }
}
