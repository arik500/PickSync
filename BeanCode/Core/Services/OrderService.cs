using BeanCode.Core.DTOs;
using BeanCode.Core.Entity;
using BeanCode.Core.Enums;
using BeanCode.Core.Exceptions;
using BeanCode.Core.Interfaces;
using BeanCode.Data.Context;
using System;
using System.Text;

namespace BeanCode.Core.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IdentityService _identityService;
        private readonly ApplicationContext _applicationContext;
        private readonly ReportService _reportService;
        public OrderService(IOrderRepository orderRepository, IWarehouseRepository warehouseRepository, ApplicationContext applicationContext, IdentityService identityService, ReportService reportService)
        {
            _orderRepository = orderRepository;
            _warehouseRepository = warehouseRepository;
            _applicationContext = applicationContext;
            _identityService = identityService;
            _reportService = reportService;
        }

        public async Task CreateOrder(CreateOrderDto dto)
        {
            await _applicationContext.Database.BeginTransactionAsync();
            try
            {
                var userId = _identityService.GetUserIdFromCookie();
                StringBuilder builder = new StringBuilder();
                var productList = new List<OrderPart>();
                var products = new List<ProductMovementCreateDto>();
                foreach (var o in dto.Products)
                {
                    var warehousePart = await _warehouseRepository.FindByIdAsync(o.ProductId);
                    if (warehousePart is null)
                    {
                        builder.AppendLine($"Продукт под id:{o.ProductId} не был найден на складе");
                        continue;
                    }
                    if (warehousePart.Count - o.Count < 0)
                    {
                        builder.AppendLine($"Продукта {warehousePart.Product!.Name} не достаточно для заказа");
                        continue;
                    }

                    productList.Add(new OrderPart()
                    {
                        ProductId = o.ProductId,
                        Count = o.Count
                    });
                    products.Add(new()
                    {
                        Product = warehousePart.Product!,
                        ValueBefore = warehousePart.Count,
                        ValueAfter = warehousePart.Count - o.Count
                    });
                    warehousePart.Count -= o.Count;
                }

                if (builder.Length > 0)
                {
                    throw BusinessException.BadRequest($"При создании заказа произошли следующие ошибки:\n{builder}");
                }

                var order = new Order()
                {
                    UserCreatedId = userId,
                    OrganizationId = dto.OrganizationId,
                    Description = dto.Description,
                    Status = OrderStatus.Active,
                    Products = productList.ToList()
                };

                await _reportService.CreateProductMovementReportAsync(products, "Создание заказа");

                await _orderRepository.AddAsync(order);
                await _applicationContext.SaveChangesAsync();
                await _applicationContext.Database.CommitTransactionAsync();
            }
            catch
            {
                await _applicationContext.Database.RollbackTransactionAsync();
                throw;
            }
        }
    }
}
