using System.Linq.Expressions;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IRepositoryCRUD<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>>? queryShaper = null, bool asNoTracking = true);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task SaveChangesAsync();

        IQueryable<T> Query();
    }

}
