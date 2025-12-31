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
    public class SpectacleRepository
    : GenericRepository<SpectacleEntity>, ISpectacleRepository
    {
        public SpectacleRepository(RegieMasterContext context)
            : base(context)
        {
        }

        public Task<PagingResult<SpectacleEntity>> GetAllSpectacles(
            SpectacleOrderingCriteria criterium = SpectacleOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            // Ici on ne filtre pas : on se contente de GetAll, éventuellement trié ensuite
            return GetAll(index, count);
        }

        public Task<PagingResult<SpectacleEntity>> GetSpectaclesByName(
            string name,
            SpectacleOrderingCriteria criterium = SpectacleOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(s => s.Name.Contains(name), index, count);
        }

        public Task<PagingResult<SpectacleEntity>> GetSpectaclesByUser(
            int userId,
            SpectacleOrderingCriteria criterium = SpectacleOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(s => s.Users.Any(u => u.Id == userId), index, count);
        }
    }
}
