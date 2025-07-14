using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_ApplicationCore.Services
{
    public class UserService : IUserService
    {
        private readonly IRepositoryCRUD<User> _repositoryCRUD;
        private readonly IMapper _mapper;

        public UserService(
            IRepositoryCRUD<User> repositoryCRUD,
            IMapper mapper)
        {
            _repositoryCRUD = repositoryCRUD;
            _mapper = mapper;
        }

        public async Task<UserDTO> CreateAsync(UserCreateDTO dto)
        {
            // Map DTO → Entity
            var user = _mapper.Map<User>(dto);

            // For now, save plain password as PasswordHash
            user.PasswordHash = dto.Password;

            // Skip roles entirely for now
            user.UserRoles = [];

            await _repositoryCRUD.AddAsync(user);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<UserDTO>(user);
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<UserDTO>> GetAllAsync()
        {
            var users = await _repositoryCRUD.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDTO>>(users);
        }

        public Task<UserDTO?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<UserDTO> UpdateAsync(int id, UserUpdateDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}
