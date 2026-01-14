using ContextLib;
using Entities;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class ModeRepository
    : GenericRepository<ModeEntity>, IModeRepository
    {
        public ModeRepository(RegieMasterDbContext context)
            : base(context)
        {
        }

        public Task<PagingResult<ModeEntity>> GetAllModes(
            Expression<Func<ModeEntity, bool>> predicate,
            ModeOrderingCriteria criterium = ModeOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return GetAll(predicate, index, count);
        }

        public Task<PagingResult<ModeEntity>> GetModesByFixture(
            long fixtureId,
            ModeOrderingCriteria criterium = ModeOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(m => m.IdFixture == fixtureId, index, count);
        }
    }
}
