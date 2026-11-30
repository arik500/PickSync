using BeanCode.Core.DTOs;
using BeanCode.Core.Entity;
using BeanCode.Core.Interfaces;
using BeanCode.Data.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BeanCode.Data.Repositories
{
    public class WarehouseRepository : IWarehouseRepository
    {
        private readonly ApplicationContext _db;

        public WarehouseRepository(ApplicationContext db)
        {
            _db = db;
        }

        // Вместо Chat используйте имя сущности, которую планируете передавать
        public async Task AddAsync(WarehousePart entity)
        {
            await _db.Set<WarehousePart>().AddAsync(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(WarehousePart entity)
        {
            _db.Set<WarehousePart>().Remove(entity);
            await _db.SaveChangesAsync();
        }
        public async Task UpdateRangeAsync(List<WarehousePart> entitys)
        {
            _db.Set<WarehousePart>().UpdateRange(entitys);
            await _db.SaveChangesAsync();
        }
        public async Task UpdateAsync(WarehousePart entity)
        {
            _db.Set<WarehousePart>().Update(entity);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateForActionAsync(int id, Action<WarehousePart> updateAction)
        {
            var existingEntity = await _db.Set<WarehousePart>().FindAsync(id);
            if (existingEntity != null)
            {
                updateAction(existingEntity);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<List<ReceiptDisplayDto>> GetAllForDisplay()
        {
            return await _db.Set<WarehousePart>().AsNoTracking().Select(w => new ReceiptDisplayDto() { Id = w.Id, ProductName = w.Product!.Name }).ToListAsync();
        }
        public async Task<List<WarehousePart>> FindRangeByIdAsync(IEnumerable<int> ids)
        {
            return await _db.Set<WarehousePart>().Where(w => ids.Contains(w.Id)).Include(static w => w.Product).ToListAsync();
        }
        public async Task<WarehousePart?> FindByProductIdAsync(int id)
        {
            return await _db.Set<WarehousePart>().FirstOrDefaultAsync(w => w.Product!.Id == id);
        }
        public async Task<WarehousePart?> FindByIdAsync(int id)
        {
            return await _db.Set<WarehousePart>().Include(w => w.Product).FirstOrDefaultAsync(w => w.Id == id);
        }
        public async Task<List<WarehousePart>> GetAllActiveAsync()
        {
            return await _db.Set<WarehousePart>().AsNoTracking().Include(static w => w.Product).Where(w => w.Product!.IsActive).ToListAsync();
        }
        public async Task<List<WarehousePart>> GetAllAsync()
        {
            return await _db.Set<WarehousePart>().AsNoTracking().Include(static w => w.Product).ToListAsync();
        }
    }
}
