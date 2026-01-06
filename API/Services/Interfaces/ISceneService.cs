using DTO;
using Shared;

namespace RegieMaster.Services.Interfaces
{
    public interface ISceneService : IGenericService<SceneDto, SceneDto>
    {
        Task<bool> AddFixtureToScene(long sceneId, long fixtureId, long modeId);
        Task<bool> RemoveFixtureFromScene(long sceneId, long fixtureId);
        Task<bool> UpdateChannels(long sceneId, IEnumerable<ChannelDto> channels);
    }
}
