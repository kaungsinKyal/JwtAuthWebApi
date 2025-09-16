using Microsoft.AspNetCore.Identity;

namespace JwtAuthWebApi.Entities
{
    public class AppUser : IdentityUser
    {
        public string? FullName { get; set; }

    }
}
