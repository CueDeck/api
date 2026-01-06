using Entities;
using Shared;

namespace Repositories.Interfaces
{
    public interface ISceneRepository : IGenericRepository<SceneEntity>
    {
        Task<bool> AddFixture(long sceneId, long fixtureId, long modeId);
        Task<bool> RemoveFixture(long sceneId, long fixtureId);
        Task<bool> UpdateChannels(long sceneId, IEnumerable<ChannelEntity> channels);
    }
}
