using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;

namespace Repositories
{
    public class SpectacleFixtureRepository
        : GenericRepository<SpectacleFixtureEntity>, ISpectacleFixtureRepository
    {
        private readonly RegieMasterDbContext _context;

        public SpectacleFixtureRepository(RegieMasterDbContext context)
            : base(context)
        {
            _context = context;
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

        public async Task AddFixtureToSpectacleAsync(long spectacleId, long modeId, int address)
        {
            var spectacleFixture = new SpectacleFixtureEntity
            {
                IdSpectacle = spectacleId,
                IdMode = modeId,
                Address = address
            };

            await _context.SpectacleFixturesSet.AddAsync(spectacleFixture);
        }

        public async Task RemoveFixtureFromSpectacleAsync(long fixtureId)
        {
            var spectacleFixture = await _context.SpectacleFixturesSet
                .FirstOrDefaultAsync(sf => sf.Id == fixtureId);

            if (spectacleFixture != null)
            {
                _context.SpectacleFixturesSet.Remove(spectacleFixture);
            }
        }

        public async Task<bool> UpdateConfigs(long fixtureId, IEnumerable<(long, int)> configs)
        {
            foreach (var config in configs)
            {
                var conf = await _context.SpectacleFixtureConfigurationsSet.FirstOrDefaultAsync(c => c.IdSpectacleFixture == fixtureId && c.IdChannel == config.Item1);
                if (conf == null)
                {
                    return false;
                }
                conf.Value = config.Item2;
            }

            return true;
        }
    }
}
