using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;
using System.Linq.Expressions;

namespace Repositories
{
    public class SpectacleRepository
        : GenericRepository<SpectacleEntity>, ISpectacleRepository
    {
        private readonly RegieMasterDbContext _context;

        public SpectacleRepository(RegieMasterDbContext context)
            : base(context)
        {
            _context = context;
        }

        public Task<PagingResult<SpectacleEntity>> GetAllSpectacles(
            Expression<Func<SpectacleEntity, bool>> predicate,
            SpectacleOrderingCriteria criterium = SpectacleOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return GetAll(predicate, index, count);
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

        
        public async Task<IEnumerable<SpectacleEntity>> GetAllAsync()
        {
            return await _context.SpectaclesSet.ToListAsync();
        }

        public async Task<SpectacleEntity?> GetByIdAsync(long id)
        {
            return await _context.SpectaclesSet
                .Include(s => s.Users)
                .Include(s => s.SequenceSpectacles)
                .Include(s => s.Scenes)
                .Include(s => s.SpectacleFixtures)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<SpectacleEntity> AddAsync(string name)
        {
            var spectacle = new SpectacleEntity { Name = name };
            await _context.SpectaclesSet.AddAsync(spectacle);
            return spectacle;
        }

        public async Task UpdateNameAsync(long id, string name)
        {
            var spectacle = await _context.SpectaclesSet.FindAsync(id);
            if (spectacle != null)
            {
                spectacle.Name = name;
            }
        }

        public async Task DeleteAsync(long id)
        {
            var spectacle = await _context.SpectaclesSet.FindAsync(id);
            if (spectacle != null)
            {
                _context.SpectaclesSet.Remove(spectacle);
            }
        }

        public async Task<IEnumerable<SpectacleFixtureEntity>> GetFixturesBySpectacleIdAsync(long spectacleId)
        {
            return await _context.SpectacleFixturesSet
                .Where(sf => sf.IdSpectacle == spectacleId)
                .Include(sf => sf.Mode)
                    .ThenInclude(m => m.Fixture)
                .ToListAsync();
        }
    }
}
