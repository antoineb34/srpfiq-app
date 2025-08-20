using AutoMapper;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;

namespace SRPFIQ_ApplicationCore.MappingProfiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            // Map Entity → DTO for display
            CreateMap<User, UserDTO>();

            // Map CreateDTO → Entity
            CreateMap<UserCreateDTO, User>()
                .ForMember(dest => dest.UserRoles, opt => opt.Ignore());

            // Map UserLoginDTO to User entity for authentication
            CreateMap<User, UserLoginResponseDTO>();

            CreateMap<UserRoles, UserRolesDTO>();
        }
    }
}
