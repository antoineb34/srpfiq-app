using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_ApplicationCore.Services
{
    public class UserService(
        IRepositoryCRUD<User> repositoryUser,
        IRepositoryCRUD<UserRoles> repositoryRoles,
        IMapper mapper) : IUserService
    {
        private readonly IRepositoryCRUD<User> _repositoryUser = repositoryUser;
        private readonly IRepositoryCRUD<UserRoles> _repositoryRoles = repositoryRoles;
        private readonly IMapper _mapper = mapper;

        public async Task<UserDTO> CreateAsync(UserCreateDTO dto)
        {
            // Map DTO → Entity
            var user = _mapper.Map<User>(dto);

            // For now, save plain password as PasswordHash
            user.PasswordHash = dto.Password;

            // Skip roles entirely for now
            var allRoles = await _repositoryRoles.GetAllAsync();

            var roles = allRoles
                .Where(r => dto.UserRoleIds.Contains(r.ID))
                .ToList();

            user.UserRoles = roles;

            await _repositoryUser.AddAsync(user);
            await _repositoryUser.SaveChangesAsync();

            return _mapper.Map<UserDTO>(user);
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<UserDTO>> GetAllAsync()
        {
            var users = await _repositoryUser.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDTO>>(users);
        }

        public Task<UserDTO?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<UserDTO> UpdateAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
