using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_Infrastructure.Data;

namespace SRPFIQ_Infrastructure.Repositories
{
    public class RepositoryCRUD<T> : IRepositoryCRUD<T> where T : BaseEntity
    {
        private readonly SRPFIQContext _context;
        private readonly DbSet<T> _dbSet;
        private readonly bool _isActivatable = typeof(IActivatable).IsAssignableFrom(typeof(T));

        public RepositoryCRUD(SRPFIQContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>>? queryShaper = null, bool asNoTracking = true)
        {
            IQueryable<T> q = _dbSet;

            if (queryShaper != null)
                q = queryShaper(q);

            if (asNoTracking)
                q = q.AsNoTracking();

            return await q.ToListAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
        }

        public async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public IQueryable<T> Query() => _dbSet.AsQueryable();

        public async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet.AsQueryable();

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "ID") == id);
        }

        public IQueryable<T> Query<T>() where T : BaseEntity
        {
            return _context.Set<T>();
        }

        //public async Task<IEnumerable<T>> GetByConditionAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
        //{
        //    IQueryable<T> query = _dbSet.AsQueryable();

        //    if (includes != null && includes.Length > 0)
        //    {
        //        foreach (var include in includes)
        //        {
        //            query = query.Include(include);
        //        }
        //    }

        //    return await query.Where(predicate).ToListAsync();
        //}

        public Task<IQueryable<T>> GetByConditionAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet.AsQueryable();

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return Task.FromResult(query.Where(predicate));
        }



        private IQueryable<T> ApplyActiveFilter(IQueryable<T> query, bool includeInactive)
        {
            if (_isActivatable && !includeInactive)
            {
                query = query.Where(e => EF.Property<bool>(e, "Active"));
            }
            return query;
        }

        private static IQueryable<T> ApplyIncludes(IQueryable<T> query, Func<IQueryable<T>, IQueryable<T>>? include)
        {
            return include is null ? query : include(query);
        }

        public async Task<T?> GetByIdAsync(
            int id,
            bool includeInactive = false,
            bool noAsTracking = false,
            Func<IQueryable<T>, IQueryable<T>>? include = null,
            CancellationToken ct = default)
        {
            IQueryable<T> q = ApplyActiveFilter(_dbSet, includeInactive);
            q = ApplyIncludes(q, include);

            if (noAsTracking)
                q = q.AsNoTracking();

            return await q.FirstOrDefaultAsync(e => e.ID == id, ct);
        }

        public async Task<List<T>> ListAsync(
            Expression<Func<T, bool>>? predicate = null,
            Expression<Func<T, object>>? orderBy = null,
            bool descending = false,
            bool includeInactive = false,
            bool AsNoTracking = false,
            Func<IQueryable<T>, IQueryable<T>>? include = null,
            CancellationToken ct = default)
        {
            IQueryable<T> q = ApplyActiveFilter(_dbSet, includeInactive);

            if (predicate != null)
                q = q.Where(predicate);

            q = ApplyIncludes(q, include);

            if (orderBy != null)
                q = descending ? q.OrderByDescending(orderBy) : q.OrderBy(orderBy);

            if (AsNoTracking)
                q = q.AsNoTracking();

            return await q.ToListAsync(ct);
        }


        public async Task<List<T>> PaginatedListAsync<TKey>(
            Expression<Func<T, bool>>? predicate,
            Expression<Func<T, TKey>> orderBy,
            bool descending,
            int skip,
            int take,
            bool includeInactive = false,
            bool noAsTracking = false,
            Func<IQueryable<T>, IQueryable<T>>? include = null,
            CancellationToken ct = default)
        {
            IQueryable<T> q = ApplyActiveFilter(_dbSet, includeInactive);

            if (predicate != null)
                q = q.Where(predicate);

            q = ApplyIncludes(q, include);
            q = descending ? q.OrderByDescending(orderBy) : q.OrderBy(orderBy);

            if (noAsTracking)           
                q = q.AsNoTracking();

            return await q.Skip(skip).Take(take).ToListAsync(ct);
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken ct = default)
        {
            var q = ApplyActiveFilter(_dbSet, includeInactive: false);
            return await q.AnyAsync(e => e.ID == id, ct);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null,
                                  bool includeInactive = false,
                                  CancellationToken ct = default)
        {
            var q = ApplyActiveFilter(_dbSet, includeInactive);
            if (predicate != null) q = q.Where(predicate);
            return await q.CountAsync(ct);
        }

        public async Task<T> AddAsync(T entity, CancellationToken ct = default)
        {
            await _dbSet.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);
            return entity;
        }

        public async Task UpdateAsync(T entity, CancellationToken ct = default)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync(ct);
        }


        public async Task DeactivateAsync(T entity, CancellationToken ct = default)
        {
            if (_isActivatable && entity is IActivatable a)
            {
                a.Active = false;
                _dbSet.Update(entity);
            }
            await _context.SaveChangesAsync(ct);
        }

        public async Task ActivateAsync(T entity, CancellationToken ct = default)
        {
            if (_isActivatable && entity is IActivatable a)
            {
                a.Active = true;
                _dbSet.Update(entity);
            }
            await _context.SaveChangesAsync(ct);
        }

        public async Task HardDeleteAsync(T entity, CancellationToken ct = default)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync(ct);
        }
    }
}