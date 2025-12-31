using Entities;
using Shared.OrderingCriteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.InterfaceRepository
{
    public interface IFixtureRepository : IGenericRepository<FixtureEntity>
    {
        Task<PagingResult<FixtureEntity>> GetAllFixtures(
            FixtureOrderingCriteria criterium = FixtureOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<FixtureEntity>> GetFixturesByName(
            string name,
            FixtureOrderingCriteria criterium = FixtureOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<FixtureEntity>> GetFixturesByUser(
            int userId,
            FixtureOrderingCriteria criterium = FixtureOrderingCriteria.None,
            int index = 0,
            int count = 10);
    }
}
