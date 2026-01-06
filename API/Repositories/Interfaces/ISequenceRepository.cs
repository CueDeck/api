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
    }
}
