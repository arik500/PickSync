using BeanCode.Core.DTOs;
using BeanCode.Core.Entity;
using BeanCode.Core.Exceptions;
using BeanCode.Core.Interfaces;
using BeanCode.Data.Context;
using BeanCode.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BeanCode.Core.Services
{
    public class OrganizationService
    {
        private readonly IRepository<Organization> _organizationRepository;
        private readonly ApplicationContext _applicationContext;

        public OrganizationService(IRepository<Organization> organizationRepository, ApplicationContext applicationContext)
        {
            _organizationRepository = organizationRepository;
            _applicationContext = applicationContext;
        }
        public async Task<List<OrganizationDisplayDto>> GetAllOrganization()
        {
            return await _applicationContext.Organizations.Select(o => new OrganizationDisplayDto() { Id = o.Id, Name = o.Name}).ToListAsync();
        }
        
        public async Task<List<ReceiptDisplayDto>> GetAllProduct()
        {
            return await _applicationContext.Products.Select(p => new ReceiptDisplayDto() { Id = p.Id, ProductName = p.Name }).ToListAsync();
        }
        public async Task Register(RegisterOrganizationDto dto)
        {
            if (string.IsNullOrEmpty(dto.Contractor))
                throw BusinessException.BadRequest("Поле \"Контрагент\" оказалось пустым");
            if (string.IsNullOrEmpty(dto.Address))
                throw BusinessException.BadRequest("Поле \"Адресс\" оказалось пустым");
            if (string.IsNullOrEmpty(dto.Name))
                throw BusinessException.BadRequest("Поле \"Название\" оказалось пустым");
            if (string.IsNullOrEmpty(dto.City))
                throw BusinessException.BadRequest("Поле \"Город\" оказалось пустым");

            Organization organization = new()
            {
                Contractor = dto.Contractor,
                Name = dto.Name,
                Address = dto.Address,
                City = dto.City,
            };

            await _organizationRepository.AddAsync(organization);
        }
    }
}
