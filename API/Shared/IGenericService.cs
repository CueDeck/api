namespace Shared
{
    /// <summary>
    /// Defines a generic contract for performing basic CRUD (Create, Read, Update, Delete) operations on entities of a
    /// specified type.
    /// </summary>
    /// <remarks>The <see cref="IGenericService{TInput, TOutput}"/> interface provides asynchronous methods
    /// for retrieving, inserting, updating, and deleting entities. It is intended to be implemented by services that
    /// manage data access for various entity types, supporting flexible and reusable data operations.</remarks>
    /// <typeparam name="TInput">The type of the input entity used for insert and update operations. Must be a reference type.</typeparam>
    /// <typeparam name="TOutput">The type of the output entity returned by retrieval operations. Must be a reference type.</typeparam>
    public interface IGenericService<TInput, TOutput> 
        where TInput : class 
        where TOutput : class
    {
        Task<PagingResult<TOutput>> GetAll(int index = 0, int count = 1);
        Task<TOutput?> GetById(long id);
        Task<TOutput?> Insert(TInput input);
        Task<TOutput?> Update(long id, TInput input);
        Task<bool> Delete(long id);
    }

    /// <summary>
    /// Defines a generic repository interface for performing data access operations on entities of type <typeparamref
    /// name="T"/>.
    /// </summary>
    /// <remarks>This interface extends <see cref="IGenericService{T, T}"/>, providing a contract for
    /// repository patterns that operate on a single entity type. Implementations typically encapsulate data access
    /// logic for a specific entity, supporting operations such as querying, adding, updating, and deleting
    /// entities.</remarks>
    /// <typeparam name="T">The type of entity that the repository manages. Must be a reference type.</typeparam>
    // YOU NEED TO DELETE THIS THING ONCE YOU FIX ALL THE REFERENCES
    public interface IGenericRespository<T> : IGenericService<T, T> where T : class
    {

    }
}

