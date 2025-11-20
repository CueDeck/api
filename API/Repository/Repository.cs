using ContextLib;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class Repository<TEntity> where TEntity : class
    {
        public RegieMasterContext Context { get; set; }
        public DbSet<TEntity> Set { get; set; }

        public Repository(RegieMasterContext context){
            Context = context;
            Set = Context.Set<TEntity>();
        }

        public void Add(TEntity entity)
        {
            Set.Add(entity);
            Context.SaveChanges();
        }

        public void Remove(TEntity entity)
        {
            Set.Remove(entity);
            Context.SaveChanges();
        }

        public IEnumerable<TEntity> GetAll()
        {
            return Set.ToList();
        }

        public TEntity? GetById(params object[] keyValues)
        {
            return Set.Find(keyValues);
        }


    }
}
