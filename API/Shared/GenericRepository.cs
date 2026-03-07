using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Shared
{
    /// <summary>
    /// Provides a generic repository implementation for performing common data access operations on entities of type
    /// <typeparamref name="TEntity"/> using Entity Framework.
    /// </summary>
    /// <remarks>The <see cref="GenericRepository{TEntity}"/> class enables querying, inserting, updating, and
    /// deleting entities in a database context. It supports paging, filtering, ordering, and eager loading of related
    /// entities. This repository is intended to be used as a base for data access layers that require reusable and
    /// type-safe CRUD operations.</remarks>
    /// <typeparam name="TEntity">The type of the entity managed by the repository. Must be a reference type.</typeparam>
    public class GenericRepository<TEntity>(DbContext context) : IGenericRepository<TEntity> where TEntity : class
    {
        private readonly DbSet<TEntity> _set = context.Set<TEntity>();

        public async Task<PagingResult<TEntity>> GetAll(Expression<Func<TEntity, bool>> predicate, int index = 0, int count = 10)
        {
            var total = await _set.CountAsync();
            if (predicate is null)
            {
                var items = await _set.Skip(index * count).Take(count).ToListAsync();
                return new PagingResult<TEntity>(items, total, index, count);
            }
            return await Find(predicate, index, count);
        }

        public async Task<TEntity?> GetById(long id)
            => await _set.FindAsync(id);

        public async Task<PagingResult<TEntity>> Find(Expression<Func<TEntity, bool>> predicate, int index = 0, int count = 10)
        {
            IQueryable<TEntity> query = _set.Where(predicate);
            var total = await query.CountAsync();
            var items = await query.Skip(index * count).Take(count).ToListAsync();

            return new PagingResult<TEntity>(items, total, index, count);
        }

        public async Task<TEntity?> Insert(TEntity t)
        {
            var entry = await _set.AddAsync(t);
            return entry.Entity;

        }

        public async Task<TEntity?> Update(long id, TEntity t)
        {
            var existing = await _set.FindAsync(id);
            if (existing == null) return null;

            var entityType = context.Model.FindEntityType(typeof(TEntity));
            var keyNames = entityType!.FindPrimaryKey()!.Properties.Select(p => p.Name).ToHashSet();

            var props = typeof(TEntity).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(pi => pi.CanRead && pi.CanWrite && !keyNames.Contains(pi.Name));

            var entry = context.Entry(existing);
            foreach (var pi in props)
            {
                var val = pi.GetValue(t);
                var propEntry = entry.Property(pi.Name);
                if (propEntry.Metadata.IsKey()) continue;
                propEntry.CurrentValue = val;
                propEntry.IsModified = true;
            }

            return existing;
        }

        public async Task<bool> Delete(long id)
        {
            var existing = await _set.FindAsync(id);
            if (existing == null) return false;

            _set.Remove(existing);
            return true;
        }
    }
}
