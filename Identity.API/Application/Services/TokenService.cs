using Identity.API.Application.Interfaces;
using Identity.API.Common;
using Identity.API.Domain.Entities;
using Identity.API.Infrastructure.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Identity.API.Application.Services
{
    public class TokenService : ITokenService
    {
        private readonly JwtSettings _jwt;
        public TokenService(IOptions<JwtSettings> jwt)
        {
            _jwt = jwt.Value;
        }
        public async Task<Data> GenerateJWTToken(User user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub,user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email,user.Email.ToString()),
                new Claim(ClaimTypes.Role,user.RoleId.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: null,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(_jwt.HoursToExpire),
                signingCredentials: creds
                );

            return new Data
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                //RefreshToken = "", // You can implement refresh token generation here
                ExpiresIn = (int)TimeSpan.FromHours(_jwt.HoursToExpire).TotalSeconds
            };
        }
    }
}
