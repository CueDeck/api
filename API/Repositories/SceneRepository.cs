using ContextLib;
using Entities;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;

namespace Repositories
{
    public class SceneRepository
    : GenericRepository<SceneEntity>, ISceneRepository
    {
        public SceneRepository(RegieMasterContext context)
            : base(context)
        {
        }

        public Task<PagingResult<SceneEntity>> GetAllScenes(
            SceneOrderingCriteria criterium = SceneOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return GetAll(index, count);
        }

        public Task<PagingResult<SceneEntity>> GetScenesBySpectacle(
            long spectacleId,
            SceneOrderingCriteria criterium = SceneOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(sc => sc.IdSpectacle == spectacleId, index, count);
        }

        public Task<PagingResult<SceneEntity>> GetScenesByName(
            string name,
            SceneOrderingCriteria criterium = SceneOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(sc => sc.Name.Contains(name), index, count);
        }

        public Task<bool> AddFixture(long sceneId, long fixtureId, long modeId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> RemoveFixture(long sceneId, long fixtureId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateChannels(long sceneId, IEnumerable<ChannelEntity> channels)
        {
            throw new NotImplementedException();
        }
    }
}
