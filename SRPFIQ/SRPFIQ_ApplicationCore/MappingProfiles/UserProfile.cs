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
            CreateMap<UserCreateDTO, User>();

            // Map UserLoginDTO to User entity for authentication
            CreateMap<User, UserLoginResponseDTO>();

            CreateMap<UserRole, UserRolesDTO>();

            CreateMap<UserUpdateDTO, User>()
            .ForMember(d => d.Active, o => o.MapFrom(s => s.IsActive))
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.UserRoles, opt => opt.Ignore())
            .ForMember(dest => dest.Request, opt => opt.Ignore());
        }
    }
}
