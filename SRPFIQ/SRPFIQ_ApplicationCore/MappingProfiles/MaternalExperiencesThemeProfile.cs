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
        }
    }
}
