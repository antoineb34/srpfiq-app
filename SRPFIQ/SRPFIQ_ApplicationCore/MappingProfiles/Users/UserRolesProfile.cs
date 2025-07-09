using AutoMapper;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;


namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class UserRolesProfile : Profile
    {
        public UserRolesProfile() 
        {
            CreateMap<UserRoles, UserRolesDTO>();
            CreateMap<UserRolesDTO, UserRoles>();
        }
    }
}
