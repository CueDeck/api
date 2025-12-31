using Entities;
using Shared.OrderingCriteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.InterfaceRepository
{
    public interface ISpectacleRepository : IGenericRepository<SpectacleEntity>
    {
        Task<PagingResult<SpectacleEntity>> GetAllSpectacles(
            SpectacleOrderingCriteria criterium = SpectacleOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<SpectacleEntity>> GetSpectaclesByName(
            string name,
            SpectacleOrderingCriteria criterium = SpectacleOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<SpectacleEntity>> GetSpectaclesByUser(
            int userId,
            SpectacleOrderingCriteria criterium = SpectacleOrderingCriteria.None,
            int index = 0,
            int count = 10);
    }
}
