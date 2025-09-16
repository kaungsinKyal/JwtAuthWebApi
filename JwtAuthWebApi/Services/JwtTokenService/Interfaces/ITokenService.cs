using JwtAuthWebApi.Entities;
using JwtAuthWebApi.Services.Account.Dtos;

namespace JwtAuthWebApi.Services.JwtTokenService.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser appUser);
    }
}
