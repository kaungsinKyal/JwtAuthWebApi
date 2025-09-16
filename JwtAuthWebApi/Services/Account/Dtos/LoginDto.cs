using System.ComponentModel.DataAnnotations;

namespace JwtAuthWebApi.Services.Account.Dtos
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string? Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }
    }
}
