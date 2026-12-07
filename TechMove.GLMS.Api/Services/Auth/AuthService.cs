using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Api.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly JwtSettings _settings;

        private static readonly (string Username, string Password, string Role)[] Users =
        {
            ("admin",   "Admin@123",   "Admin"),
            ("manager", "Manager@123", "Manager")
        };

        public AuthService(IOptions<JwtSettings> settings)
        {
            _settings = settings.Value;
        }

        public LoginResponseDto? Authenticate(LoginRequestDto request)
        {
            var user = Users.FirstOrDefault(u =>
                string.Equals(u.Username, request.Username, StringComparison.OrdinalIgnoreCase)
                && u.Password == request.Password);

            if (user == default)
                return null;

            var expiresAt = DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds);

            return new LoginResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Username = user.Username,
                Role = user.Role,
                ExpiresAt = expiresAt
            };
        }
    }
}
