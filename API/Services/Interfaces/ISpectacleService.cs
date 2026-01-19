using DTO;
using Entities;
using Shared;

namespace RegieMaster.Services.Interfaces
{
    public interface ISpectacleService : IGenericService<SpectacleDto, SpectacleDto>
    {
        Task<SpectacleFixtureEntity> InsertSpectacleFixture(long idSpectacle, long idMode, int address);
        Task<bool> DeleteSpectacleFixture(long idSpectacleFixture);
        Task UpdateSpectacleOrder(long idSpectacle, List<long> orderedIds);
        Task<long> GetCount(long idUser);
    }
}
