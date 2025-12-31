using Entities;
using Shared.OrderingCriteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.InterfaceRepository
{
    public interface IModeRepository : IGenericRepository<ModeEntity>
    {
        Task<PagingResult<ModeEntity>> GetAllModes(
            ModeOrderingCriteria criterium = ModeOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<ModeEntity>> GetModesByFixture(
            long fixtureId,
            ModeOrderingCriteria criterium = ModeOrderingCriteria.None,
            int index = 0,
            int count = 10);
    }
}
