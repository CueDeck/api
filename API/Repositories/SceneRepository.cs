using ContextLib;
using Entities;
using Shared;
using Shared.InterfaceRepository;
using Shared.OrderingCriteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
