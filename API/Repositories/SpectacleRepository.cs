using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Repositories
{
    public class SpectacleRepository
        : GenericRepository<SpectacleEntity>, ISpectacleRepository
    {
        private readonly RegieMasterDbContext _context;

        [ExcludeFromCodeCoverage]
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
            // Implementation with deterministic ordering to avoid EFCore Skip/Take warning
            IQueryable<SpectacleEntity> query = _context.SpectaclesSet;

            if (predicate != null) query = query.Where(predicate);

            query = query.OrderBy(s => s.Id);

            return GetPagedFromQueryAsync(query, index, count);
        }

        public Task<PagingResult<SpectacleEntity>> GetSpectaclesByName(
            string name,
            SpectacleOrderingCriteria criterium = SpectacleOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            var query = _context.SpectaclesSet.Where(s => s.Name.Contains(name)).OrderBy(s => s.Id);
            return GetPagedFromQueryAsync(query, index, count);
        }

        public Task<PagingResult<SpectacleEntity>> GetSpectaclesByUser(
            int userId,
            SpectacleOrderingCriteria criterium = SpectacleOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            var query = _context.SpectaclesSet
                .Where(s => s.Users.Any(u => u.Id == userId))
                .OrderBy(s => s.Id);

            return GetPagedFromQueryAsync(query, index, count);
        }

        private async Task<PagingResult<SpectacleEntity>> GetPagedFromQueryAsync(IQueryable<SpectacleEntity> query, int index, int count)
        {
            var total = await query.CountAsync();
            var items = await query.Skip(index).Take(count).ToListAsync();
            return new PagingResult<SpectacleEntity>
            {
                TotalCount = total,
                PageIndex = index,
                CountPerPage = count,
                Items = items
            };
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

        public new async Task<SpectacleEntity?> Update(long id, SpectacleEntity updated)
        {
            var existing = await _context.SpectaclesSet
                .Include(s => s.Users)
                .Include(s => s.SequenceSpectacles)
                .Include(s => s.Scenes)
                .Include(s => s.SpectacleFixtures)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (existing == null) return null;

            _context.Entry(existing).CurrentValues.SetValues(updated);

            return existing;
        }

        public async Task<SpectacleEntity?> GetByIdWithRelations(long id)
        {
            return await _context.SpectaclesSet
                .Include(s => s.SpectacleFixtures)
                .FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
