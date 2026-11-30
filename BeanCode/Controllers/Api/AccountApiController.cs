using BeanCode.Core.DTOs;
using BeanCode.Core.Services;
using BeanCode.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;

namespace BeanCode.Controllers.Api
{
    [ApiExceptionFilter]
    [Route("api/account")]
    [ApiController]
    public class AccountApiController : ControllerBase
    {
        private readonly AuthorizationService _registrationService; 
        private readonly IdentityService _identityService;

        public AccountApiController(AuthorizationService registrationService, IdentityService identityService)
        {
            _registrationService = registrationService;
            _identityService = identityService;
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _identityService.DeleteCookieAsync();

            return Ok();
        }
        [HttpPost("create-account")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
        {
            await _registrationService.RegisterUserAsync(dto);

            return Ok("Аккаунт успешно создан");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto dto)
        {
            await _registrationService.LoginUserAsync(dto);

            return Ok();
        }
    }
}
