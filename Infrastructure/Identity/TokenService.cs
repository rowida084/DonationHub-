using Application.Abstractions.Services;
using Application.Options;
using Domain.Constatnts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Identity
{
    public class TokenService : ITokenService
    {
       private readonly JwtOptions _jwtOptions;
        private readonly TimeProvider _timeProvider;
        public TokenService( IOptions<JwtOptions> jwtOptions,TimeProvider timeProvider)
        {
            _jwtOptions = jwtOptions.Value;
            _timeProvider = timeProvider;
        }
        public string GenerateAccessToken(Guid userId, string email, 
            IEnumerable<string> roles)
        {
            var claims = new List<Claim>();
            claims.Add( new Claim (ClaimTypes.NameIdentifier, userId.ToString()));
            claims.Add(new Claim (ClaimTypes.Email, email));

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey!));
            var signingCredentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
            JwtSecurityToken token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                expires: _timeProvider.GetUtcNow().UtcDateTime.AddMinutes(_jwtOptions.ExpiryMinutes),
                signingCredentials:signingCredentials
                );

            var tokenHandler = new JwtSecurityTokenHandler();
            var accessToken = tokenHandler.WriteToken(token);
            return accessToken;
        }

        public string GenerateRefreshToken()
        {
            byte[] randomBytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(randomBytes);
        }

        public string HashRefreshToken(string refreshToken)
        {
            byte[] tokenBytes = Encoding.UTF8.GetBytes(refreshToken);
            byte[] hashBytes =SHA256.HashData(tokenBytes);
            return Convert.ToBase64String(hashBytes);
        }
    }
}
