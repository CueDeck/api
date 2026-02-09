using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;
using System.Diagnostics.CodeAnalysis;

namespace Repositories
{
    public class SpectacleFixtureRepository
        : GenericRepository<SpectacleFixtureEntity>, ISpectacleFixtureRepository
    {
        private readonly RegieMasterDbContext _context;

        [ExcludeFromCodeCoverage]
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
            // Vérifie que la fixture existe
            var fixtureExists = await _context.SpectacleFixturesSet.AnyAsync(sf => sf.Id == fixtureId);
            if (!fixtureExists) return false;

            var channelIds = configs.Select(c => c.Item1).ToList();

            // Charger les configurations existantes en une seule requête
            var existingConfs = await _context.SpectacleFixtureConfigurationsSet
                .Where(c => c.IdSpectacleFixture == fixtureId && channelIds.Contains(c.IdChannel))
                .ToListAsync();

            foreach (var (channelId, value) in configs)
            {
                var conf = existingConfs.SingleOrDefault(c => c.IdChannel == channelId);
                if (conf != null)
                {
                    conf.Value = value;
                    // Forcer EF Core à considérer la propriété comme modifiée
                    _context.Entry(conf).Property(nameof(conf.Value)).IsModified = true;
                }
            }

            return true;
        }
    }
}
