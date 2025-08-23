using System.Collections;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_ApplicationCore.Services
{
    public class UserService(
        IRepositoryCRUD<User> repositoryUser,
        IRepositoryCRUD<UserRoles> repositoryRoles,
        IPasswordHasher<User> passwordHasher,
        IMapper mapper) : IUserService
    {
        private readonly IRepositoryCRUD<User> _repositoryUser = repositoryUser;
        private readonly IRepositoryCRUD<UserRoles> _repositoryRoles = repositoryRoles;
        private readonly IPasswordHasher<User> _passwordHasher = passwordHasher;
        private readonly IMapper _mapper = mapper;

        public async Task<UserDTO> CreateAsync(UserCreateDTO dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.UserName))
                throw new ArgumentException("Username is required.", nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Password))
                throw new ArgumentException("Password is required.", nameof(dto));

            if (dto.UserRoleIds == null || dto.UserRoleIds.Count == 0)
                throw new ArgumentException("At least one role is required.", nameof(dto));

            var exists = await _repositoryUser.Query()
                .AnyAsync(u => u.UserName == dto.UserName);
            if (exists)
                throw new InvalidOperationException("This username is already taken.");

            var roleIds = dto.UserRoleIds.Distinct().ToList();
            var roles = await _repositoryRoles.Query()
                .Where(r => roleIds.Contains(r.ID))
                .ToListAsync();

            if (roles.Count != roleIds.Count)
                throw new KeyNotFoundException("One or more roles are invalid.");

            var user = _mapper.Map<User>(dto);
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);
            user.UserRoles = roles;

            await _repositoryUser.AddAsync(user);
            await _repositoryUser.SaveChangesAsync();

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

        public async Task<IEnumerable<UserDTO>> GetAllAsync()
        {
            var users = await _repositoryUser
                .Query()
                .Include(u => u.UserRoles)
                .AsNoTracking()
                .ToListAsync();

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
