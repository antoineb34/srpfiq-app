using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Interfaces.Users;
using System.Text;

namespace SRPFIQ_ApplicationCore.Services.Users
{
    public class UserService : IUserService
    {
        private readonly IRepositoryCRUD<User> _repositoryCRUD;
        private readonly IMapper _mapper;

        public UserService(IRepositoryCRUD<User> repositoryCRUD, IMapper mapper)
        {
            _repositoryCRUD = repositoryCRUD;
            _mapper = mapper;
        }

        public async Task<UserDTO> CreateAsync(UserDTO dto)
        {
            var user = _mapper.Map<User>(dto);
            await _repositoryCRUD.AddAsync(user);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<UserDTO>(user);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _repositoryCRUD.GetByIdAsync(id);
            if (user == null)
                return false;

            await _repositoryCRUD.DeleteAsync(user);
            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<UserDTO>> GetAllAsync()
        {
            var users = await _repositoryCRUD.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDTO>>(users);
        }

        public async Task<UserDTO?> GetByIdAsync(int id)
        {
            var user = await _repositoryCRUD.GetByIdAsync(id);
            if (user == null)
                return null;

            return _mapper.Map<UserDTO>(user);
        }

        public async Task<bool> UpdateAsync(int id, UserDTO dto)
        {
            var user = await _repositoryCRUD.GetByIdAsync(id);
            if (user == null)
                return false;

            _mapper.Map(dto, user);
            await _repositoryCRUD.UpdateAsync(user);
            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }
    }
}
