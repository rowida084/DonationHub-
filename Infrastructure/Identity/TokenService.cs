using Application.Abstractions.Services;
using Application.Options;
using Domain.Constatnts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Identity
{
    public class TokenService : ITokenService
    {
       private readonly JwtOptions _jwtOptions;
        public TokenService(IOptions<JwtOptions> jwtOptions) 
        {
            _jwtOptions = jwtOptions.Value;
        }
        public string GenerateAccessToken(Guid userId, string email, 
            IEnumerable<string> roles)
        {
            var claims = new List<Claim>();
            claims.Add( new Claim (ClaimTypes.NameIdentifier, userId.ToString()));
            claims.Add(new Claim (ClaimTypes.Email, email));
           
           foreach (var role in roles)
            {
                if(role==ApplicationRoles.Admin)
                    claims.Add(new Claim (ClaimTypes.Role, ApplicationRoles.Admin));
                else if (role == ApplicationRoles.CampaignManager)
                    claims.Add(new Claim(ClaimTypes.Role, ApplicationRoles.CampaignManager));
                else if(role==ApplicationRoles.Donor)
                    claims.Add(new Claim(ClaimTypes.Role, ApplicationRoles.Donor));
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey!));
            var signingCredentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
            JwtSecurityToken token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes),
                signingCredentials:signingCredentials
                );

            var tokenHandler = new JwtSecurityTokenHandler();
            var accessToken = tokenHandler.WriteToken(token);
            return accessToken;
        }

        
    }
}
