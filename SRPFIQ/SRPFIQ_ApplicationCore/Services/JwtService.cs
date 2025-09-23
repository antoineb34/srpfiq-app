using System.Security.Claims;
using System.Text;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace SRPFIQ_ApplicationCore.Services
{
    public class JwtService(IConfiguration config) : IJwtService
    {
        private readonly IConfiguration _config = config;

        public string GenerateToken(User user)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.ID.ToString()),
                new(JwtRegisteredClaimNames.UniqueName, user.UserName),
                new(JwtRegisteredClaimNames.GivenName, user.FirstName ?? ""),
                new(JwtRegisteredClaimNames.FamilyName, user.LastName ?? ""),
                new("MustChangePassword", user.MustChangePassword.ToString())
            };

            var roles = user.UserRoles?.Where(r => !string.IsNullOrEmpty(r?.Name)).ToList();

            if (roles == null || roles.Count == 0)
                throw new InvalidOperationException("User must have at least one role.");

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.ID.ToString()));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(8),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}