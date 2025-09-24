using AutoMapper;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.DTO.Resources;
using System.Linq;
using SRPFIQ_ApplicationCore.DTO.CreateResourceCities;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class ResourceCitiesProfile : Profile
    {
        public ResourceCitiesProfile()
        {  
            // City
            CreateMap<ResourceCities, ResourceCitiesDTO>();
            CreateMap<ResourceCitiesDTO, ResourceCities>();
            CreateMap<ResourceCities, CreateResourceCitiesDTO>();
            CreateMap<CreateResourceCitiesDTO, ResourceCities>();
        }
    }
}


