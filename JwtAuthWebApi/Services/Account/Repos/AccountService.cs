using JwtAuthWebApi.AppDatabases;
using JwtAuthWebApi.Entities;
using JwtAuthWebApi.Services.Account.Dtos;
using JwtAuthWebApi.Services.Account.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace JwtAuthWebApi.Services.Account.Repos
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManagerAppUser;
        private readonly SqlServerDbConnection _context;
        public AccountService(SqlServerDbConnection context, UserManager<AppUser> userManager)
        {
            _userManagerAppUser = userManager;
            _context = context;
        }

        public async Task<AppUser> GetAppUserByEmailAsync(string email)
        {
            AppUser? appUser = await _userManagerAppUser.FindByEmailAsync(email);
            return appUser!;
        }

        public async Task<bool> LoginAsync(AppUser user, string password)
        {
           return await _userManagerAppUser.CheckPasswordAsync(user, password);
        }

        public async Task Register(RegisterDto registerDto)
        {
            var user = new AppUser()
            {
                FullName = registerDto.FullName,
                UserName = registerDto.UserName,
                Email = registerDto.Email,
            };
            IdentityResult createdUser = await _userManagerAppUser.CreateAsync(user, registerDto.Password!);
            if (!createdUser.Succeeded)
            {
                var errors = createdUser.Errors.Select(e => e.Description);
                throw new Exception(string.Join(", ", errors));
            }
            IdentityResult roleResult = await _userManagerAppUser.AddToRoleAsync(user, "User");
            // I got error here. 
            //Store does not implement IUserRoleStore<TUser>.
            // New User has been saved in AspNetUsers table but role is not assigned.

        }
    }
}
