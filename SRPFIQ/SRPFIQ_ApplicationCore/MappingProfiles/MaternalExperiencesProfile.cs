using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.CreateMaternalExperiencesDTO;
using SRPFIQ_ApplicationCore.DTO.MaternalExperiencesDTO;
using SRPFIQ_ApplicationCore.DTO.UpdateMaternalExperiencesDTO;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class MaternalExperiencesProfile : Profile
    {
        public MaternalExperiencesProfile()
        {
            CreateMap<MaternalExperiences, MaternalExperiencesDTO>();
            CreateMap<MaternalExperiencesDTO, MaternalExperiences>();

            CreateMap<MaternalExperiences, MaternalExperiencesDTO>()
                .ForMember(dest => dest.MaternalExperiencesThemes, opt => opt.MapFrom(src =>
                    src.MaternalExperiences_MaternalExperiencesThemes
                        .Select(link => link.MaternalExperiencesThemes)));
            CreateMap<MaternalExperiencesDTO, MaternalExperiences>()
                .ForMember(dest => dest.MaternalExperiences_MaternalExperiencesThemes, opt => opt.MapFrom(src =>
                    src.MaternalExperiencesThemes.Select(theme => new MaternalExperiences_MaternalExperiencesThemes
                    {
                        IdMaternalExperiencesThemes = theme.ID
                    })));

            CreateMap<MaternalExperiences, CreateMaternalExperiencesDTO>();
            CreateMap<CreateMaternalExperiencesDTO, MaternalExperiences>();

            CreateMap<MaternalExperiences, UpdateMaternalExperiencesDTO>();
            CreateMap<UpdateMaternalExperiencesDTO, MaternalExperiences>();
                


        }
    }
}
