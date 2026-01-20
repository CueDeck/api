using Entities;
using Shared;
using Shared.OrderingCriteria;

namespace Repositories.Interfaces
{
    public interface IModeRepository : IGenericRepository<ModeEntity>
    {
        /*Task<PagingResult<ModeEntity>> GetAllModes(
            ModeOrderingCriteria criterium = ModeOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<ModeEntity>> GetModesByFixture(
            long fixtureId,
            ModeOrderingCriteria criterium = ModeOrderingCriteria.None,
            int index = 0,
            int count = 10);*/
        Task<ModeEntity?> GetByIdWithChannels(long id);
    }
}
