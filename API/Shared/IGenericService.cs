namespace Shared
{
    /// <summary>
    /// Defines a generic contract for performing basic CRUD (Create, Read, Update, Delete) operations on entities of a
    /// specified type.
    /// </summary>
    /// <remarks>The <see cref="IGenericService{TInput, TOutput}"/> interface provides asynchronous methods
    /// for retrieving, inserting, updating, and deleting entities. It is intended to be implemented by services that
    /// manage data access for various entity types, supporting flexible and reusable data operations.</remarks>
    /// <typeparam name="TInput">The type of the dto entity used for insert and update operations. Must be a reference type.</typeparam>
    /// <typeparam name="TOutput">The type of the output entity returned by retrieval operations. Must be a reference type.</typeparam>
    public interface IGenericService<TInput, TOutput> 
        where TInput : class 
        where TOutput : class
    {
        Task<PagingResult<TOutput>> GetAll(long id, int index = 0, int count = 10);
        Task<TOutput?> GetById(long id);
        Task<TOutput?> Insert(long? id, TInput dto);
        Task<TOutput?> Update(long id, TInput dto);
        Task<bool> Delete(long id);
    }
}