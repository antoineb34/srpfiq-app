using System.Collections;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using System.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace SRPFIQ_ApplicationCore.Services
{
    public class UserService(
        IRepositoryCRUD<User> repositoryUser,
        IRepositoryCRUD<UserRole> repositoryRoles,
        IPasswordHasher<User> passwordHasher,
        IJwtService jwt,
        IMapper mapper) : IUserService
    {
        private readonly IRepositoryCRUD<User> _repositoryUser = repositoryUser;
        private readonly IRepositoryCRUD<UserRole> _repositoryRoles = repositoryRoles;
        private readonly IPasswordHasher<User> _passwordHasher = passwordHasher;
        private readonly IJwtService _jwt = jwt;
        private readonly IMapper _mapper = mapper;

        public async Task<UserDTO?> CreateAsync(UserCreateDTO dto, CancellationToken ct)
        {
            var roleIds = dto.UserRoleIds?.Distinct().ToList() ?? [];

            var roles = _repositoryRoles.GetByCondition(predicate: r => r.Active && roleIds.Contains(r.ID));

            var user = _mapper.Map<User>(dto);
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);
            user.UserRoles = await roles.ToListAsync(cancellationToken: ct);

            await _repositoryUser.AddAsync(user, ct);

            return _mapper.Map<UserDTO>(user);
        }

        public async Task<IEnumerable<UserRolesDTO>> GetUserRoles()
        {
            var roles = await _repositoryRoles.GetAllAsync();
            return _mapper.Map<IEnumerable<UserRolesDTO>>(roles);
        }

        public async Task<IEnumerable<UserDTO>> GetAllAsync(CancellationToken ct)
        {
            var users = await _repositoryUser.GetAllAsync(
                q => q.Include(u => u.UserRoles),
                asNoTracking: false
            );

            return _mapper.Map<IEnumerable<UserDTO>>(users);
        }

        public async Task<UserDTO> UpdateAsync(int id, UserUpdateDTO dto)
        {
            var user = await _repositoryUser.GetByIdAsyncWithTracking(id, u => u.UserRoles) ?? throw new KeyNotFoundException($"User with id {id} not found.");
            _mapper.Map(dto, user);

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);
            }

            if (dto.UserRoleIds is not null)
            {
                var roleIds = dto.UserRoleIds.Distinct().ToList();
                var roles = _repositoryRoles.GetByCondition(
                    r => r.Active && roleIds.Contains(r.ID)
                );

                user.UserRoles = await roles.ToListAsync();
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

        public async Task<string?> ReinitialiserMotDePasseAsync(int id)
        {
            var user = await _repositoryUser.GetByIdAsync(id);

            if (user is null) return null;

            const int length = 8;
            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string special = "!@#$%&*()-_=+[]{}<>?/";

            var rand = new Random();

            // Garantir au moins un caractère de chaque type
            var password = new StringBuilder();
            password.Append(upper[rand.Next(upper.Length)]);
            password.Append(lower[rand.Next(lower.Length)]);
            password.Append(digits[rand.Next(digits.Length)]);
            password.Append(special[rand.Next(special.Length)]);

            // Remplir le reste avec un mélange
            string allChars = upper + lower + digits + special;
            for (int i = password.Length; i < length; i++)
            {
                password.Append(allChars[rand.Next(allChars.Length)]);
            }

            // Mélanger les caractères pour éviter les motifs prévisibles
            var nouveauMotDePasse = new string(password.ToString().OrderBy(c => rand.Next()).ToArray());

            user.MustChangePassword = true;
            user.PasswordHash = _passwordHasher.HashPassword(user, nouveauMotDePasse);

            await _repositoryUser.UpdateAsync(user);
            await _repositoryUser.SaveChangesAsync();
            return nouveauMotDePasse;
        }

        public async Task<List<UserDTO>> GetAllAssignedAsync(string requestStatus)
        {
            var query = _repositoryUser.GetByCondition(
                u => u.Request.Any()
                );

            if (requestStatus == "terminees")
            {
                DateTime seuil = DateTime.Now.AddMonths(-3);
                query = query.Where(u => u.Request.Any(r => r.ClosedDate != null && r.ClosedDate >= seuil));
            }
            else
            {
                query = query.Where(u => u.Request.Any(r => r.ClosedDate == null));
            }

            query = query.OrderBy(u => u.LastName).ThenBy(u => u.FirstName);

            return _mapper.Map<List<UserDTO>>(query);
        }

        public async Task<UserDTO?> GetByIdAsync(int id)
        {
            var user = await _repositoryUser.GetByIdAsync(id, u => u.UserRoles);

            return _mapper.Map<UserDTO>(user);
        }

        public async Task<bool> GetByCourrielAsync(string courriel)
        {
            return await _repositoryUser.ExistsAsync(u => u.UserName == courriel);
        }

        public async Task<IEnumerable<UserDTO>> GetAllAsync(bool? active, CancellationToken ct)
        {
            var entities = await _repositoryUser.GetAllAsync(q =>
            {
                IQueryable<User> query = q;

                if (active.HasValue)
                    query = query.Where(u => u.Active == active.Value);

                query = query.Include(u => u.UserRoles);

                return query
                    .OrderBy(u => u.LastName)
                    .ThenBy(u => u.FirstName);
            }, asNoTracking: true);

            return _mapper.Map<IEnumerable<UserDTO>>(entities);
        }

        public async Task<string> ChangePasswordAsync(string resetToken, string newPassword)
        {
            if (!_jwt.TryValidatePasswordResetToken(resetToken, out var userId)) return "invalid_reset_token";

            var user = await _repositoryUser.GetByIdAsyncWithTracking(userId);
            if (user is null) return "user_not_found";

            var hasher = new PasswordHasher<User>();
            var verify = hasher.VerifyHashedPassword(user, user.PasswordHash, newPassword);
            if (verify == PasswordVerificationResult.Success) return "password_unchanged";

            user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);
            user.MustChangePassword = false;

            await _repositoryUser.UpdateAsync(user);
            await _repositoryUser.SaveChangesAsync();
            return "success";
        }
    }
}
