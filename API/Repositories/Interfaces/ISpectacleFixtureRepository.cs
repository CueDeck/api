using Entities;
using Shared;
using Shared.OrderingCriteria;
using System.Diagnostics.CodeAnalysis;

namespace Repositories.Interfaces
{
    public interface ISpectacleFixtureRepository : IGenericRepository<SpectacleFixtureEntity>
    {
        [ExcludeFromCodeCoverage]
        Task<PagingResult<SpectacleFixtureEntity>> GetBySpectacle(
            long spectacleId,
            SpectacleFixtureOrderingCriteria criterium = SpectacleFixtureOrderingCriteria.None,
            int index = 0,
            int count = 10);

        [ExcludeFromCodeCoverage]
        Task<PagingResult<SpectacleFixtureEntity>> GetByMode(
            long modeId,
            SpectacleFixtureOrderingCriteria criterium = SpectacleFixtureOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<SpectacleFixtureEntity> AddFixtureToSpectacleAsync(long spectacleId, long modeId, int address);
        Task RemoveFixtureFromSpectacleAsync(long fixtureId);
        Task<bool> UpdateConfigs(long fixtureId, IEnumerable<(long, int)> configs);
        Task<bool> UpdateAddress(long fixtureSpectacleId, int address);
    }
}

