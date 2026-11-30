using BeanCode.Core.Entity;
using BeanCode.Core.Interfaces;
using BeanCode.Data.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BeanCode.Data.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationContext _db;

        public OrderRepository(ApplicationContext db)
        {
            _db = db;
        }

        // Вместо Chat используйте имя сущности, которую планируете передавать
        public async Task AddAsync(Order entity)
        {
            await _db.Set<Order>().AddAsync(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Order entity)
        {
            _db.Set<Order>().Remove(entity);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Order entity)
        {
            _db.Set<Order>().Update(entity);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateForActionAsync(int id, Action<Order> updateAction)
        {
            var existingEntity = await _db.Set<Order>().FindAsync(id);
            if (existingEntity != null)
            {
                updateAction(existingEntity);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<Order?> FindByIdAsync(int id)
        {
            return await _db.Set<Order>().Include(static o => o.Products).FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await _db.Set<Order>().AsNoTracking().AsSplitQuery().Include(static o => o.Products).ToListAsync();
        }
    }
}
