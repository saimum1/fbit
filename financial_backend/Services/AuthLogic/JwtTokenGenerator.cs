using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using garmentsiq.Models;

namespace garmentsiq.Services
{
    public class JwtTokenGenerator
    {
        private readonly IConfiguration _config;

        public JwtTokenGenerator(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim("Id", user.Id.ToString()),
                new Claim("Guid", user.Guid.ToString()),
                new Claim("UserCode", user.UserCode ?? ""),
                new Claim("Email", user.Email ?? ""),
                new Claim("FullName", user.FullName ?? ""),
                new Claim("RoleId", user.RoleId?.ToString() ?? ""),
                new Claim("PermissionGroupId", user.PermissionGroupId?.ToString() ?? ""),
                new Claim("IsActive", user.IsActive.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]!)
            );

            var creds = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256
            );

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
 