using Entities;
using Shared;
using Shared.OrderingCriteria;

namespace Repositories.Interfaces
{
    public interface ISequenceRepository : IGenericRepository<SequenceEntity>
    {
        Task<IEnumerable<SequenceEntity>> GetAllAsync(long idSpectacle, int index = 0, int count = 10);
        Task<SequenceEntity?> GetByIdAsync(long id);
        Task<SequenceEntity> AddAsync(long spectacleId, string name, DateOnly dateCreation, DateOnly dateLastModif);
        Task<SequenceEntity> UpdateAsync(long id, string name, DateOnly dateCreation, DateOnly dateLastModif);
        Task DeleteAsync(long id);
        Task UpdateOrder(long id, int newOrder);
    }
}
