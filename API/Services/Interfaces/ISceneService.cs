using DTO;
using Shared;

namespace RegieMaster.Services.Interfaces
{
    public interface ISceneService : IGenericService<SceneDto, SceneDto>
    {
        Task<bool> AddFixtureToScene(long sceneId, long fixtureId, long modeId);
        Task<bool> RemoveFixtureFromScene(long sceneId, long fixtureId);
        Task<bool> UpdateChannels(long sceneId, IEnumerable<ChannelUpdateConfigDto> configs);

        Task<int> GetCountBySpectacle(long spectacleId);
        Task<PagingResult<SceneDto>> GetBySequence(long sequenceId, int index = 0, int count = 10);
        Task<SceneDetailDto?> GetDetail(long id);
        Task<bool> RunScene(long sceneId);
    }
}
