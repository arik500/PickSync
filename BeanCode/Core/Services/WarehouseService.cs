using BeanCode.Core.DTOs;
using BeanCode.Core.Entity;
using BeanCode.Core.Exceptions;
using BeanCode.Core.Interfaces;
using BeanCode.Data.Context;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace BeanCode.Core.Services
{
    public class WarehouseService
    {
        private readonly IWarehouseRepository _warehousePartRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly ReportService _reportService;
        private readonly ApplicationContext _db;


        public WarehouseService(IWarehouseRepository warehousePartRepository, IRepository<Product> productRepository, ReportService reportService, ApplicationContext applicationContext)
        {
            _warehousePartRepository = warehousePartRepository;
            _productRepository = productRepository;
            _reportService = reportService;
            _db = applicationContext;
        }

        public async Task Receipt(List<ReceiptDto> dtos)
        {
            if (dtos == null) return;
            await _db.Database.BeginTransactionAsync();
            try
            {
                var errors = new StringBuilder();

                var products = new List<ProductMovementCreateDto>();

                foreach (var d in dtos)
                {
                    var w = await _warehousePartRepository.FindByIdAsync(d.WarehousePartId);
                    if (w is null)
                    {
                        errors.AppendLine($"Товар с id:{d.WarehousePartId} не найден в базе данных.");
                        continue;
                    }

                    products.Add(new ProductMovementCreateDto()
                    {
                        Product = w.Product!,
                        ValueBefore = w.Count,
                        ValueAfter = w.Count + d.ModifiedValue,
                    });
                    w.Count += d.ModifiedValue;
                }

                if (errors.Length > 0)
                {
                    throw BusinessException.BadRequest($"Ошибка проведения накладной:\n{errors}");
                }

                await _db.SaveChangesAsync();

                await _reportService.CreateProductMovementReportAsync(products, "Приемка товара");
                await _db.Database.CommitTransactionAsync();
            }
            catch
            {
                await _db.Database.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task RegisterProduct(RegisterProductDto dto)
        {
            var product = new Product()
            {
                Name = dto.Name,
                Category = dto.Category,
                Price = dto.Price,
                IsActive = true
            };
            await _productRepository.AddAsync(product);

            var warehousePart = new WarehousePart()
            {
                Product = product,
                Count = 0
            };
            await _warehousePartRepository.AddAsync(warehousePart);
        }
        public async Task<List<WarehousePart>> GetWarehousePositions()
        {
            List<WarehousePart> warehouse = await _warehousePartRepository.GetAllActiveAsync();
            return warehouse;
        }
    }
}
