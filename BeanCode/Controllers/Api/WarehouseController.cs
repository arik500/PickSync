using BeanCode.Core.DTOs;
using BeanCode.Core.Services;
using BeanCode.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BeanCode.Controllers.Api
{

    [Route("api/[controller]")]
    [ApiExceptionFilter]
    [Authorize(Roles = "admin")]
    [ApiController]
    public class WarehouseController : ControllerBase
    {
        private readonly WarehouseService _warehouseService;

        public WarehouseController(WarehouseService warehouseService)
        {
            _warehouseService = warehouseService;
        }

        [HttpPatch("receipt")]
        public async Task<IActionResult> Receipt([FromBody] List<ReceiptDto> dto)
        {
            await _warehouseService.Receipt(dto);

            return Ok("Товар успешно заристрирован");
        }

        [HttpPost("register-product")]
        public async Task<IActionResult> RegisterProduct([FromBody] RegisterProductDto dto)
        {
            await _warehouseService.RegisterProduct(dto);

            return Ok("Продукт успешно зарегестрирован");
        }
    }
}
