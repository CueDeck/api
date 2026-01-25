using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;
using System.Linq.Expressions;

namespace Repositories
{
    public class FixtureRepository
        : GenericRepository<FixtureEntity>, IFixtureRepository
    {
        private readonly RegieMasterDbContext _context;

        public FixtureRepository(RegieMasterDbContext context)
            : base(context)
        {
            _context = context;
        }

        public Task<PagingResult<FixtureEntity>> GetAllFixtures(
            Expression<Func<FixtureEntity, bool>> predicate,
            FixtureOrderingCriteria criterium = FixtureOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return GetAll(predicate, index, count);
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

        public async Task<List<ModeEntity>> GetAllModes(long fixtureId)
        {
            return await _context.ModesSet
                .Where(m => m.IdFixture == fixtureId)
                .Include(m => m.Channels)
                .ToListAsync();
        }

        public async Task<int> GetCount()
        {
            return await _context.FixturesSet.CountAsync();
        }

        public async Task<List<FixtureEntity>> GetFixturesBySpectacle(long spectacleId)
        {
            var sfs = await _context.SpectacleFixturesSet
                .Where(sf => sf.IdSpectacle == spectacleId)
                .Include(sf => sf.Mode)
                    .ThenInclude(m => m.Channels)
                .Include(sf => sf.Mode)
                    .ThenInclude(m => m.Fixture)
                .ToListAsync();

            var fixtures = sfs
                .GroupBy(sf => sf.Mode.IdFixture)
                .Select(g =>
                {
                    var fixture = g.First().Mode.Fixture;
                    fixture.Modes = g.Select(sf => sf.Mode).Distinct().ToList();
                    return fixture;
                })
                .ToList();

            return fixtures;
        }

        public async Task<List<FixtureEntity>> GetFixturesByScene(long sceneId)
        {
            return await _context.ScenesSet
                .Where(s => s.Id == sceneId)
                .SelectMany(s => s.SpectacleFixtures)
                .Select(sf => sf.Mode.Fixture)
                .Distinct()
                .ToListAsync();
        }

        // TODO: Change the logic to get all the spectaclefixture in the spectacle but not in the scene
        public async Task<List<FixtureEntity>> GetUnusedFixtures(long? spectacleId = null, long? sceneId = null)
        {
            IQueryable<FixtureEntity> allFixtures = _context.FixturesSet;

            if (spectacleId.HasValue)
            {
                var usedFixtureIds = await _context.SpectacleFixturesSet
                    .Where(sf => sf.IdSpectacle == spectacleId.Value)
                    .Select(sf => sf.Mode.IdFixture)
                    .Distinct()
                    .ToListAsync();

                return await allFixtures
                    .Where(f => !usedFixtureIds.Contains(f.Id))
                    .ToListAsync();
            }

            if (sceneId.HasValue)
            {
                var usedFixtureIds = await _context.ScenesSet
                    .Where(s => s.Id == sceneId.Value)
                    .SelectMany(s => s.SpectacleFixtures)
                    .Select(sf => sf.Mode.IdFixture)
                    .Distinct()
                    .ToListAsync();

                return await allFixtures
                    .Where(f => !usedFixtureIds.Contains(f.Id))
                    .ToListAsync();
            }

            return await allFixtures.ToListAsync();
        }

        public async Task<IEnumerable<FixtureEntity>> GetAllAsync()
        {
            return await _context.FixturesSet.ToListAsync();
        }

        public async Task<FixtureEntity?> GetByIdAsync(long id)
        {
            return await _context.FixturesSet
                .Include(f => f.Users)
                .Include(f => f.Modes)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<FixtureEntity> AddAsync(string name, string manufacturer, string reference)
        {
            var fixture = new FixtureEntity
            {
                Name = name,
                Manufacturer = manufacturer,
                Reference = reference
            };

            await _context.FixturesSet.AddAsync(fixture);
            return fixture;
        }

        public async Task UpdateAsync(long id, string name, string manufacturer, string reference)
        {
            var fixture = await _context.FixturesSet.FindAsync(id);
            if (fixture != null)
            {
                fixture.Name = name;
                fixture.Manufacturer = manufacturer;
                fixture.Reference = reference;
            }
        }

        public async Task DeleteAsync(long id)
        {
            var fixture = await _context.FixturesSet.FindAsync(id);
            if (fixture != null)
            {
                _context.FixturesSet.Remove(fixture);
            }
        }

        public async Task<(SpectacleFixtureEntity Fixture, List<SpectacleFixtureConfigurationEntity> Configurations)> GetByIdWithConfigurationsAsync(long id)
        {
            var fixture = await _context.SpectacleFixturesSet
                .Include(s => s.Channels)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (fixture == null)
            {
                throw new ArgumentException("SpectacleFixture {id} not found");
            }

            var configurations = await _context.Set<SpectacleFixtureConfigurationEntity>()
                .Where(spc => spc.IdSpectacleFixture == id)
                .ToListAsync();

            

            return (fixture, configurations);
        }
    }
}
