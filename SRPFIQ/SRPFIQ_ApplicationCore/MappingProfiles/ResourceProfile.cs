using AutoMapper;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.DTO.Resources;
using System.Linq;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class ResourceProfile : Profile
    {
        public ResourceProfile()
        {
            // Mapping des BusinessHours
            CreateMap<ResourceBusinessHours, ResourceBusinessHoursDTO>();
            CreateMap<ResourceBusinessHoursDTO, ResourceBusinessHours>();

            // DTO -> Entité
            CreateMap<ResourcesDTO, Resources>()
                .ForMember(dest => dest.City, opt => opt.Ignore())
                .ForMember(dest => dest.ResourceCategories, opt => opt.Ignore());

            // Entité -> DTO
            CreateMap<Resources, ResourcesDTO>()
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
                .ForMember(dest => dest.ResourceCategories,
                    opt => opt.MapFrom(src => src.ResourceCategories));

            CreateMap<ResourceBusinessHours, ResourceBusinessHoursDTO>();
            CreateMap<ResourceBusinessHoursDTO, ResourceBusinessHours>();
        }
    }
}


