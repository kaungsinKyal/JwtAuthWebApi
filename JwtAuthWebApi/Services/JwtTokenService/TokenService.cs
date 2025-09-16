using JwtAuthWebApi.Entities;
using JwtAuthWebApi.Services.Account.Dtos;
using JwtAuthWebApi.Services.JwtTokenService.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace JwtAuthWebApi.Services.JwtTokenService
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        private readonly SymmetricSecurityKey _key;
        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
            _key= new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
        }
        public string CreateToken(AppUser appUser)
        {
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, appUser.Id),
                new Claim(ClaimTypes.Name, appUser.UserName!),
                new Claim(ClaimTypes.Email, appUser.Email!),
                
            };
            SigningCredentials creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);
            var tokenDescriptor = new SecurityTokenDescriptor()
                                    {
                                        Subject = new ClaimsIdentity(claims),
                                        Expires = DateTime.Now.AddDays(7),
                                        SigningCredentials = creds,
                                        Issuer = _configuration["Jwt:Issuer"],
                                        Audience = _configuration["Jwt:Audience"]

                                    };
            // how to create token with claims?
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
