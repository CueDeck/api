using DTO;
using Shared;

namespace RegieMaster.Services.Interfaces
{
    public interface IFixtureService : IGenericService<FixtureDto, FixtureDto>
    {
        Task<int> GetCount();
        Task<IEnumerable<ModeDto>> GetModesForFixture(long fixtureId);
        Task<IEnumerable<FixtureDto>> GetFixturesBySpectacle(long spectacleId);
        Task<IEnumerable<FixtureDto>> GetFixturesByScene(long sceneId);
        Task<IEnumerable<FixtureDto>> GetUnusedFixtures(long spectacleId, long sceneId);
        Task<IEnumerable<SceneDetailChannelDto>> GetConfig(long id);
        Task<bool> UpdateConfigs(long fixtureId, IEnumerable<ChannelUpdateConfigDto> configs);
        IEnumerable<string> GetChannelType();
        Task<bool> UpdateAddress(long fixtureSpectacleId, int address);
    }
}
