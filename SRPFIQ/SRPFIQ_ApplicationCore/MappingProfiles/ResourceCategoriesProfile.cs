using AutoMapper;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.DTO.Resources;
using System.Linq;
using SRPFIQ_ApplicationCore.DTO.CreateResourceCategories;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class ResourceCategoriesProfile : Profile
    {
        public ResourceCategoriesProfile()
        {
            // Catégories
            CreateMap<ResourceCategories, ResourceCategoriesDTO>()
                .ForMember(dest => dest.Resources, opt => opt.MapFrom(src => src.Resources));
            CreateMap<ResourceCategoriesDTO, ResourceCategories>();

            CreateMap<ResourceCategories, CreateResourceCategoriesDTO>();
            CreateMap<CreateResourceCategoriesDTO, ResourceCategories>();
        }
    }
}