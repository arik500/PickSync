using BeanCode.Core.Entity;
using BeanCode.Core.Interfaces;
using BeanCode.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace BeanCode.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationContext _db;
        public UserRepository(ApplicationContext db)
        {
            _db = db;
        }
        public async Task AddAsync(User user)
        {
            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();
        }
        public async Task DeleteAsync(User user)
        {
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
        }
        public async Task UpdateAsync(User user)
        {
            _db.Users.Update(user);
            await _db.SaveChangesAsync();
        }
        public async Task UpdateForActionAsync(int userId, Action<User> updateAction)
        {
            var existingUser = await _db.Users.FindAsync(userId);
            if (existingUser != null)
            {
                updateAction(existingUser);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<User?> FindByIdAsync(int id)
        {
            User? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
            return user;
        }
        public async Task<User?> FindByLoginAsync(string login)
        {
            User? user = await _db.Users.FirstOrDefaultAsync(u => u.Login == login);
            return user;
        }
        public async Task<List<User>> GetAllAsync()
        {
            return await _db.Users.ToListAsync();
        }
    }
}
