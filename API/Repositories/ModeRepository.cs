using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class ModeRepository
    : GenericRepository<ModeEntity>, IModeRepository
    {
        private readonly RegieMasterDbContext _context;

        public ModeRepository(RegieMasterDbContext context)
            : base(context)
        {
            _context  = context;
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

        public async Task<ModeEntity?> GetByIdWithChannels(long id)
        {
            return await _context.ModesSet
                .Include(m => m.Channels)
                .Include(m => m.SpectacleFixtures)
                .FirstOrDefaultAsync(m => m.Id == id);
        }
    }
}
