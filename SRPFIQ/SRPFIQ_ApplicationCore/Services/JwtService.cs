using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SRPFIQ_ApplicationCore.DTO.Auth;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;

namespace SRPFIQ_ApplicationCore.Services
{
    public class JwtService(IConfiguration config) : IJwtService
    {
        private readonly IConfiguration _config = config;

        public TokenResult GenerateAccessToken(User user)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.ID.ToString()),
                new(JwtRegisteredClaimNames.UniqueName, user.UserName ?? string.Empty),
                new(JwtRegisteredClaimNames.GivenName, user.FirstName ?? string.Empty),
                new(JwtRegisteredClaimNames.FamilyName, user.LastName ?? string.Empty),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
            };

            var roles = user.UserRoles?.Where(r => !string.IsNullOrEmpty(r?.Name)).ToList();
            if (roles is null || roles.Count == 0) throw new InvalidOperationException("User must have at least one role.");
            foreach (var role in roles) claims.Add(new Claim(ClaimTypes.Role, role.ID.ToString()));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var lifetimeHours = int.TryParse(_config["Jwt:AccessHours"], out var h) ? h : 8;
            var lifetime = TimeSpan.FromHours(lifetimeHours);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.Add(lifetime),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return new TokenResult(tokenString, (int)lifetime.TotalSeconds);
        }

        public TokenResult GeneratePasswordResetToken(User user)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.ID.ToString()),
                new(JwtRegisteredClaimNames.UniqueName, user.UserName ?? string.Empty),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
                new("scope", "pwd_reset_only")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var minutes = int.TryParse(_config["Jwt:PasswordResetMinutes"], out var m) ? m : 10;
            var lifetime = TimeSpan.FromMinutes(minutes);

            var audience = _config["Jwt:PasswordResetAudience"] ?? _config["Jwt:Audience"];

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.Add(lifetime),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return new TokenResult(tokenString, (int)lifetime.TotalSeconds);
        }

        public bool TryValidatePasswordResetToken(string token, out int userId)
        {
            userId = 0;
            var handler = new JwtSecurityTokenHandler();
            var parms = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _config["Jwt:Issuer"],
                ValidAudience = _config["Jwt:PasswordResetAudience"] ?? _config["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!)),
                NameClaimType = JwtRegisteredClaimNames.Sub,
                RoleClaimType = ClaimTypes.Role
            };

            ClaimsPrincipal principal;
            try { principal = handler.ValidateToken(token, parms, out _); }
            catch { return false; }

            var scope = principal.FindFirst("scope")?.Value;
            if (!string.Equals(scope, "pwd_reset_only", StringComparison.Ordinal)) return false;

            var sub = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                   ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return int.TryParse(sub, out userId) && userId > 0;
        }
    }
}
