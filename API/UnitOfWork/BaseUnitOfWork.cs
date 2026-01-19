using ContextLib;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace UnitOfWork
{
    public abstract class BaseUnitOfWork : IDisposable
    {
        protected BaseUnitOfWork(RegieMasterDbContext context)
        {
            Context = context;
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
            // Laisse remonter l’exception EF pour que le service/contrôleur voie l’erreur
            var result = await Context.SaveChangesAsync();

            // Détacher les entités suivies
            foreach (var entity in Context.ChangeTracker.Entries()
                .Where(e => e.State != EntityState.Detached))
            {
                entity.State = EntityState.Detached;
            }
            return result;
        }
    }
}
