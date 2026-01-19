using DTO;
using Entities;
using Shared;

namespace RegieMaster.Services.Interfaces
{
    public interface ISpectacleService : IGenericService<SpectacleDto, SpectacleDto>
    {
        Task<SpectacleFixtureEntity> InsertSpectacleFixture(long idSpectacle, long idMode, int address);
        Task<bool> DeleteSpectacleFixture(long idSpectacleFixture);
        Task updateSpectacleOrder(long idSpectacle, List<long> orderedIds);
    }
}
