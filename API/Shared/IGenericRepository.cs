using System.Linq.Expressions;

namespace Shared
{
    /// <summary>
    /// Defines a generic repository interface for performing data access operations on entities of type <typeparamref
    /// name="T"/>.
    /// </summary>
    /// <remarks>This interface extends <see cref="IGenericService{T, T}"/>, providing a contract for
    /// repository patterns that operate on a single entity type. Implementations typically encapsulate data access
    /// logic for a specific entity, supporting operations such as querying, adding, updating, and deleting
    /// entities.</remarks>
    /// <typeparam name="T">The type of entity that the repository manages. Must be a reference type.</typeparam>
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        Task<PagingResult<TEntity>> GetAll(Expression<Func<TEntity, bool>> predicate, int index = 0, int count = 10);
        Task<TEntity?> GetById(params object[] id);
        Task<PagingResult<TEntity>> Find(Expression<Func<TEntity, bool>> predicate, int index = 0, int count = 10);
        Task<TEntity?> Insert(TEntity t);
        Task<TEntity?> Update(object id, TEntity t);
        Task<bool> Delete(object id);
    }
}
