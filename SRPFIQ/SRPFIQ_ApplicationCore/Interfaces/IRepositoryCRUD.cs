using SRPFIQ_ApplicationCore.Entites;
using System.Linq.Expressions;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IRepositoryCRUD<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>>? queryShaper = null, bool asNoTracking = true);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task SaveChangesAsync();

        IQueryable<T> Query();
        IQueryable<T> Query<T>() where T : BaseEntity;

        Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes);

        Task<IEnumerable<T>> GetByConditionAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);


        //New functionalities for the repo.

        // Get by ID (supports includes)
        Task<T?> GetByIdAsync(
            int id,
            bool NoAsTracking = false,
            Func<IQueryable<T>, IQueryable<T>>? include = null,
            CancellationToken ct = default);

        // List with optional filtering + ordering + includes
        Task<List<T>> ListAsync(
            Expression<Func<T, bool>>? predicate = null,
            Expression<Func<T, object>>? orderBy = null,
            bool descending = false,
            bool NoAsTracking = false,
            Func<IQueryable<T>, IQueryable<T>>? include = null,
            CancellationToken ct = default);
        
            Task<List<TResult>> ListAsync<TResult>(
                Expression<Func<T, bool>>? predicate,
                Expression<Func<T, TResult>> selector,
                bool asNoTracking = true,
                CancellationToken ct = default);

        // Paginated list with filtering + ordering + includes
        Task<List<T>> PaginatedListAsync<TKey>(
            Expression<Func<T, bool>>? predicate,
            Expression<Func<T, TKey>> orderBy,
            bool descending,
            int skip,
            int take,
            bool NoAsTracking = false,
            Func<IQueryable<T>, IQueryable<T>>? include = null,
            CancellationToken ct = default);

        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate,
                           CancellationToken ct = default);

        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null,
                     CancellationToken ct = default);

        // Commands
        Task<T> AddAsync(T entity, CancellationToken ct = default);
        Task UpdateAsync(T entity, CancellationToken ct = default);
        Task DeactivateAsync(T entity, CancellationToken ct = default);
        Task ActivateAsync(T entity, CancellationToken ct = default);
        Task HardDeleteAsync(T entity, CancellationToken ct = default);
    }
}
