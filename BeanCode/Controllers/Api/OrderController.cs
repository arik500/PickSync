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
    public class OrderController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrderController(OrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            await _orderService.CreateOrder(dto);

            return Ok("Заказ успешно создан");
        }
    }
}
