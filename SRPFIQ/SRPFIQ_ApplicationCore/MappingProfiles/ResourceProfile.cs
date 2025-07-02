using AutoMapper;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.DTO;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class ResourceProfile : Profile
    {
        public ResourceProfile() 
        {
            CreateMap<Resources, ResourceDTO>();
            CreateMap<ResourceDTO, Resources>();
        }
    }
}
