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
    public class FixtureRepository
    : GenericRepository<FixtureEntity>, IFixtureRepository
    {
        public FixtureRepository(RegieMasterContext context)
            : base(context)
        {
        }

        public Task<PagingResult<FixtureEntity>> GetAllFixtures(
            FixtureOrderingCriteria criterium = FixtureOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return GetAll(index, count);
        }

        public Task<PagingResult<FixtureEntity>> GetFixturesByName(
            string name,
            FixtureOrderingCriteria criterium = FixtureOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(f => f.Name.Contains(name), index, count);
        }

        public Task<PagingResult<FixtureEntity>> GetFixturesByUser(
            int userId,
            FixtureOrderingCriteria criterium = FixtureOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(f => f.Users.Any(u => u.Id == userId), index, count);
        }
    }
}
