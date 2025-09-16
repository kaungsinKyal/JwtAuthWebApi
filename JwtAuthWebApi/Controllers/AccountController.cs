using JwtAuthWebApi.Services.Account.Dtos;
using JwtAuthWebApi.Services.Account.Interfaces;
using JwtAuthWebApi.Services.JwtTokenService.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuthWebApi.Controllers
{
    [Route("api/account")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ITokenService _tokenService;
        public AccountController(IAccountService accountService, ITokenService tokenService)
        {
            _accountService = accountService;
            _tokenService = tokenService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterDto registerDto)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                await _accountService.Register(registerDto);
                return StatusCode(200);
            }
            catch (Exception ex)
            {
                return StatusCode(500);
            }
            
        }
        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginDto loginDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
               var appUser = await _accountService.GetAppUserByEmailAsync(loginDto.Email!);
                if(appUser is null)
                {
                    return Unauthorized("Invalid email or password.");
                }
                bool result = await _accountService.LoginAsync(appUser, loginDto.Password!);
                if(!result)
                {
                    return Unauthorized("Invalid email or password.");
                }
                var token = _tokenService.CreateToken(appUser);
                return Ok(new { token });

            }
            catch(Exception ex)
            {
                return BadRequest();
            }
            
        }
    }
}
