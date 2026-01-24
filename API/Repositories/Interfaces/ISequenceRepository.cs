using Entities;
using Shared;
using Shared.OrderingCriteria;

namespace Repositories.Interfaces
{
    public interface ISequenceRepository : IGenericRepository<SequenceEntity>
    {
        /*Task<PagingResult<SequenceEntity>> GetAllSequences(
            SequenceOrderingCriteria criterium = SequenceOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<SequenceEntity>> GetSequencesBySpectacle(
            long spectacleId,
            SequenceOrderingCriteria criterium = SequenceOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<SequenceEntity>> GetSequencesByName(
            string name,
            SequenceOrderingCriteria criterium = SequenceOrderingCriteria.None,
            int index = 0,
            int count = 10);*/

        Task<IEnumerable<SequenceEntity>> GetAllAsync();
        Task<SequenceEntity?> GetByIdAsync(long id);
        Task<SequenceEntity> AddAsync(long spectacleId, string name, DateOnly dateCreation, DateOnly dateLastModif);
        Task<SequenceEntity> UpdateAsync(long id, string name, DateOnly dateCreation, DateOnly dateLastModif);
        Task DeleteAsync(long id);
        Task UpdateOrder(long id, int newOrder);
    }
}
