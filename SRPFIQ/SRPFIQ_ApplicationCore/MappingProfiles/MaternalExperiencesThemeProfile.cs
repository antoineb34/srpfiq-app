using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.MaternalExperiencesThemesDTO;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class MaternalExperiencesThemesProfile : Profile
    {
        public MaternalExperiencesThemesProfile()
        {
            CreateMap<MaternalExperiencesThemes, MaternalExperiencesThemesDTO>();
            CreateMap<MaternalExperiencesThemesDTO, MaternalExperiencesThemes>();

            CreateMap<MaternalExperiencesThemes, TablePivotMaternalExperiencesThemesDTO>();
            CreateMap<TablePivotMaternalExperiencesThemesDTO, MaternalExperiencesThemes>();

            CreateMap<MaternalExperiences_MaternalExperiencesThemes, MaternalExperiencesThemesDTO>()
                .ForMember(dest => dest.ID, opt => opt.MapFrom(src => src.MaternalExperiencesThemes.ID))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.MaternalExperiencesThemes.Code))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.MaternalExperiencesThemes.Name))
                .ForMember(dest => dest.IsPrenatal, opt => opt.MapFrom(src => src.MaternalExperiencesThemes.IsPrenatal)); ;
            CreateMap<MaternalExperiencesThemesDTO, MaternalExperiences_MaternalExperiencesThemes>();

        }
    }
}
