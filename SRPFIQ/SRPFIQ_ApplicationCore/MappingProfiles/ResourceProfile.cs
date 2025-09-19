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
            // DTO -> Entité
            CreateMap<ResourcesDTO, Resources>()
                .ForMember(dest => dest.City, opt => opt.Ignore()) // on gère City manuellement
                .ForMember(dest => dest.ResourceCategories, opt => opt.Ignore()); // on gère les catégories manuellement

            // Entité -> DTO
            CreateMap<Resources, ResourcesDTO>()
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
                .ForMember(dest => dest.ResourceCategories,
                    opt => opt.MapFrom(src => src.ResourceCategories));

            // City
            CreateMap<ResourceCities, ResourceCitiesDTO>();
            CreateMap<ResourceCitiesDTO, ResourceCities>();

            // Catégories
            CreateMap<ResourceCategories, ResourceCategoriesDTO>();
            CreateMap<ResourceCategoriesDTO, ResourceCategories>();
        }
    }
}


