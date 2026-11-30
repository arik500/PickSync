using BeanCode.Core.DTOs;
using BeanCode.Core.Services;
using BeanCode.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BeanCode.Controllers.Api
{
    [ApiExceptionFilter]
    [Authorize(Roles = "admin")]
    [Route("api/organization")]
    [ApiController]
    public class ApiOrganizationController : ControllerBase
    {
        private readonly OrganizationService _organizationService;

        public ApiOrganizationController(OrganizationService organizationService)
        {
            _organizationService = organizationService;
        }

        [HttpPost("register-organization")]
        public async Task<IActionResult> RegisterOrganization([FromBody] RegisterOrganizationDto dto)
        {
            await _organizationService.Register(dto);

            return Ok("Организация успешно создана");
        }
    }
}
