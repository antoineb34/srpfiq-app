using System.Collections;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Exceptions;
using System.Net.Http.Headers;

namespace SRPFIQ_ApplicationCore.Services
{
    public class UserService(
        IRepositoryCRUD<User> repositoryUser,
        IRepositoryCRUD<UserRole> repositoryRoles,
        IPasswordHasher<User> passwordHasher,
        IMapper mapper) : IUserService
    {
        private readonly IRepositoryCRUD<User> _repositoryUser = repositoryUser;
        private readonly IRepositoryCRUD<UserRole> _repositoryRoles = repositoryRoles;
        private readonly IPasswordHasher<User> _passwordHasher = passwordHasher;
        private readonly IMapper _mapper = mapper;

        public async Task<UserDTO?> CreateAsync(UserCreateDTO dto, CancellationToken ct)
        {
            var user = _mapper.Map<User>(dto);
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            await _repositoryUser.AddAsync(user, ct);

            return _mapper.Map<UserDTO>(user);
        }

        public async Task<IEnumerable<UserRolesDTO>> GetUserRoles()
        {
            var roles = await _repositoryRoles.GetAllAsync();
            return _mapper.Map<IEnumerable<UserRolesDTO>>(roles);
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<UserDTO>> GetAllAsync(CancellationToken ct)
        {
            var users = await _repositoryUser.ListAsync(ct);

            return _mapper.Map<IEnumerable<UserDTO>>(users);
        }

        public Task<UserDTO?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<UserDTO> UpdateAsync(int id, UserUpdateDTO dto)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ActivateAsync(int id)
        {
            var user = await _repositoryUser.GetByIdAsync(id);
            if (user is null) return false;
            await _repositoryUser.ActivateAsync(user);
            await _repositoryUser.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var user = await _repositoryUser.GetByIdAsync(id);
            if (user is null) return false;
            await _repositoryUser.DeactivateAsync(user);
            await _repositoryUser.SaveChangesAsync();
            return true;
        }


        public Task<bool> HardDeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
