using JwtAuthWebApi.Entities;
using JwtAuthWebApi.Services.Account.Dtos;

namespace JwtAuthWebApi.Services.Account.Interfaces
{
    public interface IAccountService
    {
        Task Register(RegisterDto registerDto);
        Task<AppUser> GetAppUserByEmailAsync(string email);
        Task<bool> LoginAsync(AppUser user, string password);
    }
}
