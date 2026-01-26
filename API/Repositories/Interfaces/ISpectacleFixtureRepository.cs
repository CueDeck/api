using Entities;
using Shared;
using Shared.OrderingCriteria;

namespace Repositories.Interfaces
{
    public interface ISpectacleFixtureRepository : IGenericRepository<SpectacleFixtureEntity>
    {
        Task<PagingResult<SpectacleFixtureEntity>> GetBySpectacle(
            long spectacleId,
            SpectacleFixtureOrderingCriteria criterium = SpectacleFixtureOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<SpectacleFixtureEntity>> GetByMode(
            long modeId,
            SpectacleFixtureOrderingCriteria criterium = SpectacleFixtureOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task AddFixtureToSpectacleAsync(long spectacleId, long modeId, int address);
        Task RemoveFixtureFromSpectacleAsync(long fixtureId);
        Task<bool> UpdateConfigs(long fixtureId, IEnumerable<(long, int)> configs);
    }
}

