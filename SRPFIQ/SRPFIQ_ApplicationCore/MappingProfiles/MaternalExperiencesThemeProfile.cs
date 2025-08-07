using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.MaternalExperiencesDTO;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class MaternalExperiencesProfile : Profile
    {
        public MaternalExperiencesProfile()
        {
            CreateMap<MaternalExperiences, MaternalExperiencesDTO>();
            CreateMap<MaternalExperiencesDTO, MaternalExperiences>();
        }
    }
}
