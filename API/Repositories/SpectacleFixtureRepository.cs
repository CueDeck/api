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
    public class SpectacleFixtureRepository
    : GenericRepository<SpectacleFixtureEntity>, ISpectacleFixtureRepository
    {
        public SpectacleFixtureRepository(RegieMasterContext context)
            : base(context)
        {
        }

        public Task<PagingResult<SpectacleFixtureEntity>> GetBySpectacle(
            long spectacleId,
            SpectacleFixtureOrderingCriteria criterium = SpectacleFixtureOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(sf => sf.IdSpectacle == spectacleId, index, count);
        }

        public Task<PagingResult<SpectacleFixtureEntity>> GetByMode(
            long modeId,
            SpectacleFixtureOrderingCriteria criterium = SpectacleFixtureOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(sf => sf.IdMode == modeId, index, count);
        }
    }
}
