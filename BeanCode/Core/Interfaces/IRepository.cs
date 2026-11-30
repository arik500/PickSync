namespace BeanCode.Core.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> FindByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task UpdateForActionAsync(int id, Action<T> updateAction);
    }
}
