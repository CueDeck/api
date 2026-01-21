using Entities;
using Shared;

namespace Repositories.Interfaces
{
    public interface ISceneRepository : IGenericRepository<SceneEntity>
    {
        Task<bool> AddFixture(long sceneId, long fixtureId, long modeId);
        Task<bool> RemoveFixture(long sceneId, long fixtureId);
        Task<bool> UpdateChannels(long sceneId, IEnumerable<ChannelEntity> channels);

        Task<IEnumerable<SceneEntity>> GetAllAsync();
        Task<SceneEntity?> GetByIdAsync(long id);
        Task<(SceneEntity? Scene, List<ConfigurationEntity> Configurations, List<ChannelEntity> Channels)> GetByIdWithConfigurationsAsync(long id);
        Task<SceneEntity> AddAsync(long spectacleId, string name, int time, int fadeIn, int fadeOut, int intensity, DateTime date);
        Task UpdateAsync(long id, string name, int time, int fadeIn, int fadeOut, int intensity, DateTime date);
        Task DeleteAsync(long id);

        Task<int> GetCountBySpectacle(long spectacleId);
        Task<PagingResult<SceneEntity>> GetScenesBySequence(long sequenceId, int index = 0, int count = 10);
    }
}
