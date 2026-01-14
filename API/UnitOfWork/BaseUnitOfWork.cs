using ContextLib;
using Microsoft.EntityFrameworkCore;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitOfWork
{
    public abstract class BaseUnitOfWork : IDisposable
    {
        protected BaseUnitOfWork(RegieMasterDbContext context)
        {
            Context = context;
            Context.Database.EnsureCreated();
        }
        protected RegieMasterDbContext Context { get; set; }

        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed && disposing)
            {
                Context.Dispose();
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public GenericRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            return new GenericRepository<TEntity>(Context);
        }

        public async virtual Task RejectChangesAsync()
        {
            foreach (var entry in Context.ChangeTracker.Entries()
                .Where(e => e.State != EntityState.Unchanged))
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.State = EntityState.Detached;
                        break;
                    case EntityState.Modified:
                    case EntityState.Deleted:
                        await entry.ReloadAsync();
                        break;
                }
            }
        }

        public virtual async Task<int> SaveChangesAsync()
        {
            int result = 0;
            try
            {
                result = await Context.SaveChangesAsync();
            }
            catch
            {
                await RejectChangesAsync();
                return -1;
            }
            foreach (var entity in Context.ChangeTracker.Entries()
                .Where(e => e.State != EntityState.Detached))
            {
                entity.State = EntityState.Detached;
            }
            return result;
        }
    }

}
