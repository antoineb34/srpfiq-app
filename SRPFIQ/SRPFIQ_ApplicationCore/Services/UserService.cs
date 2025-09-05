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
            var users = await _repositoryUser.ListAsync(
                predicate: null,
                orderBy: u => u.ID,
                descending: false,
                include: q => q.Include(u => u.UserRoles)
            );

            return _mapper.Map<IEnumerable<UserDTO>>(users);
        }

        public Task<UserDTO?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<UserDTO> UpdateAsync(int id, UserUpdateDTO dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var user = await _repositoryUser.GetByIdAsync(
                id,
                include: q => q.Include(u => u.UserRoles)
            ) ?? throw new KeyNotFoundException($"User with ID {id} not found.");

            if (!string.IsNullOrWhiteSpace(dto.UserName) &&
                !dto.UserName.Equals(user.UserName, StringComparison.OrdinalIgnoreCase))
            {
                var exists = await _repositoryUser.ExistsAsync(u => u.UserName == dto.UserName);
                if (exists) throw new InvalidOperationException("This username is already taken.");
                user.UserName = dto.UserName!;
            }

            if (dto.FirstName is not null) user.FirstName = dto.FirstName;
            if (dto.LastName is not null) user.LastName = dto.LastName;
            if (dto.MustChangePassword.HasValue) user.MustChangePassword = dto.MustChangePassword.Value;
            if (dto.Active.HasValue) user.Active = dto.Active.Value;

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);
                user.MustChangePassword = false;
            }

            if (dto.UserRoleIds is not null)
            {
                var ids = dto.UserRoleIds.Distinct().ToList();
                var roles = ids.Count == 0
                    ? []
                    : await _repositoryRoles.ListAsync(r => ids.Contains(r.ID));

                if (roles.Count != ids.Count)
                    throw new KeyNotFoundException("One or more roles are invalid.");

                user.UserRoles = roles;
            }

            await _repositoryUser.UpdateAsync(user);
            await _repositoryUser.SaveChangesAsync();

            return _mapper.Map<UserDTO>(user);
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
