using Entities;
using Shared.OrderingCriteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.InterfaceRepository
{
    public interface ISceneRepository : IGenericRepository<SceneEntity>
    {
        Task<PagingResult<SceneEntity>> GetAllScenes(
            SceneOrderingCriteria criterium = SceneOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<SceneEntity>> GetScenesBySpectacle(
            long spectacleId,
            SceneOrderingCriteria criterium = SceneOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<SceneEntity>> GetScenesByName(
            string name,
            SceneOrderingCriteria criterium = SceneOrderingCriteria.None,
            int index = 0,
            int count = 10);
    }
}
