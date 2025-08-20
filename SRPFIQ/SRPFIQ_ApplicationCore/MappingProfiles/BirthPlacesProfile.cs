using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.BirthPlacesDTO;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class BirthPlacesProfile : Profile
    {
        public BirthPlacesProfile()
        {
            CreateMap<BirthPlaces, BirthPlacesDTO>();
            CreateMap<BirthPlacesDTO, BirthPlaces>();
        }
    }
}
