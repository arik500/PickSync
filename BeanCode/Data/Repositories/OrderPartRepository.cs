using BeanCode.Core.Entity;
using BeanCode.Core.Interfaces;
using BeanCode.Data.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BeanCode.Data.Repositories
{
    public class OrderPartRepository : IOrderPartRepository
    {
        private readonly ApplicationContext _db;

        public OrderPartRepository(ApplicationContext db)
        {
            _db = db;
        }

        // Вместо Chat используйте имя сущности, которую планируете передавать
        public async Task AddAsync(OrderPart entity)
        {
            await _db.Set<OrderPart>().AddAsync(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(OrderPart entity)
        {
            _db.Set<OrderPart>().Remove(entity);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(OrderPart entity)
        {
            _db.Set<OrderPart>().Update(entity);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateForActionAsync(int id, Action<OrderPart> updateAction)
        {
            var existingEntity = await _db.Set<OrderPart>().FindAsync(id);
            if (existingEntity != null)
            {
                updateAction(existingEntity);
                await _db.SaveChangesAsync();
            }
        }
        public async Task<List<OrderPart>?> FindALlByOrderIdAsync(int id)
        {
            return await _db.Set<OrderPart>().Include(static o => o.Order).Include(static o => o.Product).Where(o => o.Order!.Id == id).ToListAsync();
        }
        public async Task<OrderPart?> FindByIdAsync(int id)
        {
            return await _db.Set<OrderPart>().Include(static o => o.Order).Include(static o => o.Product).FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<OrderPart>> GetAllAsync()
        {
            return await _db.Set<OrderPart>().AsNoTracking().AsSplitQuery().Include(static o => o.Order).Include(static o => o.Product).ToListAsync();
        }
    }
}
