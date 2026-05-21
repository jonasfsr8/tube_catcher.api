using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using tube_catcher.core.Entities;
using tube_catcher.module.Events.Authentication;
using tube_catcher.module.Interfaces;
using tube_catcher.root.DTOs;

namespace tube_catcher.root.Services
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettingsDto _settings;

        public JwtService(IOptions<JwtSettingsDto> settings)
        {
            _settings = settings.Value;
        }

        public JwtTokenResult GeneretToke(User user)
        {
            var key = Encoding.UTF8.GetBytes(_settings.Key);

            var createdAt = DateTime.UtcNow;
            var expiresAt = createdAt.AddHours(_settings.ExpireHours);

            var claims = new[]
            {
                new Claim("sub", user.Id.ToString()),
                new Claim("name", user.Name),
                new Claim("email", user.Email)
            };

            var tokenDescriptor = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                notBefore: createdAt,
                expires: expiresAt,
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256)
            );

            var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

            return new JwtTokenResult
            {
                Token = token,
                CreatedAt = createdAt,
                ExpiresAt = expiresAt
            };
        }
    }
}
