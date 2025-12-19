using Application.Repositories;
using Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Persistence.Context;
using System.Linq.Expressions;

namespace Persistence.Repository
{
    public class Repository<T> : IRepository<T> where T : class, IEntityBase, new()
    {
        protected readonly AppDbContext appDbContext; //context
        protected DbSet<T> dbSet; //dbSet

        public Repository(AppDbContext context)
        {
            appDbContext = context;
            dbSet = appDbContext.Set<T>();
        }

        #region read methods
        // DÜZƏLİŞ
        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        {
            IQueryable<T> query = dbSet.AsNoTracking(); // Nəticəni dəyişənə mənimsədirik
            if (predicate is not null) query = query.Where(predicate);
            return await query.CountAsync();
        }

        public IQueryable<T> Find(Expression<Func<T, bool>> predicate, bool enableTracking = false)
        {
            IQueryable<T> query = dbSet;
            if (!enableTracking) query = query.AsNoTracking();
            return query.Where(predicate);
        }

        public async Task<IList<T>> GetAllAsync(Expression<Func<T, bool>> predicate = null, Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, bool enableTracking = false)
        {
            IQueryable<T> queryable = dbSet;
            if (!enableTracking) queryable = queryable.AsNoTracking();
            if (include is not null) queryable = include(queryable);
            if (predicate is not null) queryable = queryable.Where(predicate);
            if (orderBy is not null) return await orderBy(queryable).ToListAsync();

            return await queryable.ToListAsync();
        }

        public async Task<IList<T>> GetAllByPagingAsync(Expression<Func<T, bool>> predicate = null, Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, bool enableTracking = false, int currentPage = 1, int pageSize = 3)
        {
            IQueryable<T> queryable = dbSet;
            if (!enableTracking) queryable = queryable.AsNoTracking();
            if (include is not null) queryable = include(queryable);
            if (predicate is not null) queryable = queryable.Where(predicate);
            if (orderBy is not null)
                return await orderBy(queryable).Skip((currentPage - 1) * pageSize).Take(pageSize).ToListAsync();

            return await queryable.Skip((currentPage - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<T> GetAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null, bool enableTracking = false, int currentPage = 1, int pageSize = 3)
        {
            IQueryable<T> queryable = dbSet;
            if (!enableTracking) queryable = queryable.AsNoTracking();
            if (include is not null) queryable = include(queryable);

            //queryable.Where(predicate);

            return await queryable.FirstOrDefaultAsync(predicate);

        }
        #endregion

        #region write methods
        public async Task AddAsync(T entity)
        {
            await dbSet.AddAsync(entity);
        }

        public async Task AddRangeAsync(IList<T> entities)
        {
            await dbSet.AddRangeAsync(entities);
        }

        public async Task HardDeleteAsync(T entity)
        {
            await Task.Run(() => dbSet.Remove(entity));
        }

        public async Task HardDeleteRangeAsync(IList<T> entity)
        {
            await Task.Run(() => dbSet.RemoveRange(entity));
        }

        //public async Task SoftDeleteAsync(T entity)
        //{
        //    await Task.Run(() => dbSet.Update(entity));
        //}

        public async Task<T> UpdateAsync(T entity)
        {
            await Task.Run(() => dbSet.Update(entity));
            return entity;
        }
        #endregion

        #region save methods
        //public async ValueTask DisposeAsync() => await appDbContext.DisposeAsync();

        public int Save() => appDbContext.SaveChanges();

        public async Task<int> SaveAsync() => await appDbContext.SaveChangesAsync();
        #endregion

    }
}
