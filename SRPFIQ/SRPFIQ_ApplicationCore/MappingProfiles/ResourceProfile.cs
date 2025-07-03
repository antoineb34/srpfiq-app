using AutoMapper;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.DTO.Resources;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class ResourceProfile : Profile
    {
        public ResourceProfile() 
        {
            CreateMap<Resources, ResourcesDTO>();
            CreateMap<ResourcesDTO, Resources>();
        }
    }
}
