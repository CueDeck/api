using ContextLib;
using Microsoft.EntityFrameworkCore;
using Shared;
using System.Linq;
using System.Linq.Expressions;

namespace Repository
{
    public class GenericRepository<TEntity> : IGenericRespository<TEntity> where TEntity : class
    {
        public RegieMasterContext Context { get; set; }
        public DbSet<TEntity> Set { get; set; }

        public GenericRepository(RegieMasterContext context){
            Context = context;
            Set = Context.Set<TEntity>();
        }

        public Task<PagingResult<TEntity>> GetAll(int index = 0, int count = 1)
        {
            return Task.FromResult(GetItems(index, count));
        }

        public virtual async Task<TEntity?> GetById(object id)
        => await Set.FindAsync(id);

        public virtual PagingResult<TEntity> GetItems(Expression<Func<TEntity, bool>>? filter = null,
                                             int index = 0, int count = 10,
                                             params string[] includeProperties)
            => GetItems(filter, null, index, count, includeProperties);

        public virtual PagingResult<TEntity> GetItems(Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
                                             int index = 0, int count = 10,
                                             params string[] includeProperties)
            => GetItems(null, orderBy, index, count, includeProperties);

        public virtual PagingResult<TEntity> GetItems(int index = 0, int count = 10,
                                             params string[] includeProperties)
            => GetItems(null, null, index, count, includeProperties);

        public virtual PagingResult<TEntity> GetItems(Expression<Func<TEntity, bool>>? filter = null,
                                             Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
                                             int index = 0, int count = 10,
                                             params string[] includeProperties)
        {
            IQueryable<TEntity> query = Set;
            if (filter != null)
            {
                query = query.Where(filter);
            }
            foreach (string includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            long totalCount = query.LongCount();
            if (orderBy != null)
            {
                query = orderBy(query);
            }
            return new PagingResult<TEntity>
            {
                TotalCount = totalCount,
                PageIndex = index,
                CountPerPage = count,
                Items = query.Skip(index * count)
                        .Take(count)
                        .ToList()
            };
        }

        public virtual Task<TEntity?> Insert(TEntity entity)
        {
            if (Set.Entry(entity).IsKeySet)
                return Task.FromResult<TEntity?>(null);
            var entry = Set.Add(entity);
            return Task.FromResult<TEntity?>(entry.Entity);
        }

        public virtual void Insert(params TEntity[] entities)
        {
            foreach (var entity in entities)
            {
                Insert(entity);
            }
        }

        public virtual async Task<bool> Delete(object id)
        {
            TEntity? entity = Set.Find(id);
            if (entity == null) return false;
            Delete(entity);
            return true;
        }

        public virtual void Delete(TEntity entity)
        {
            Set.Remove(entity);
        }

        public virtual Task<TEntity> Update(object id, TEntity entity)
        {
            Set.Update(entity);
            return Task.FromResult(entity);
        }
    }
}
