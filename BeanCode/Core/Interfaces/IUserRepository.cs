using BeanCode.Core.Entity;

namespace BeanCode.Core.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> FindByLoginAsync(string login);
    }
}
