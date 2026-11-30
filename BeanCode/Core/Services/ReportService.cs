using BeanCode.Core.DTOs;
using BeanCode.Core.Entity;
using BeanCode.Core.Exceptions;
using BeanCode.Core.Interfaces;
using BeanCode.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace BeanCode.Core.Services
{
    public class ReportService
    {
        private readonly IdentityService _identityService;
        private readonly IUserRepository _userRepository;
        private readonly IRepository<ProductMovement> _productMovementsRepository;
        private readonly ApplicationContext _applicationContext;

        public ReportService(IdentityService identityService, IUserRepository userRepository, IRepository<ProductMovement> productMovementsRepository, ApplicationContext applicationContext)
        {
            _identityService = identityService;
            _userRepository = userRepository;
            _productMovementsRepository = productMovementsRepository;
            _applicationContext = applicationContext;
        }

        public async Task<List<ProductMovementReportDto>> GetAllProductMovementReportsAsync()
        {
            return await _applicationContext.ProductMovements
                .AsNoTracking()
                .Select(pm => new ProductMovementReportDto()
                {
                    CreatedAt = pm.CreatedAt,
                    UserName = pm.User!.FirstName + " " + pm.User!.LastName,
                    Description = pm.Description,
                    Products = pm.Products.Select(p => new ProductListForProductReportDto()
                    {
                        Name = p.Product.Name,
                        ValueBefore = p.ValueBefore,
                        ValueAfter = p.ValueAfter
                    }).ToList()
                }).ToListAsync();
        }

        public async Task<ProductMovement> CreateProductMovementReportAsync(List<ProductMovementCreateDto> products, string description)
        {
            var userId = _identityService.GetUserIdFromCookie();
            if(await _userRepository.FindByIdAsync(userId) is null)
                throw BusinessException.Forbid("Не авторизованный пользователь");

            var report = new ProductMovement()
            {
                UserId = userId,
                Description = description,
                Products = products.Select(p => new ProductMovementPart()
                {
                    ProductId = p.Product.Id,
                    ValueAfter = p.ValueAfter,
                    ValueBefore = p.ValueBefore
                }).ToList()
            };

            await _productMovementsRepository.AddAsync(report);

            return report;
        }

    }
}
