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
    public class SequenceRepository
        : GenericRepository<SequenceEntity>, ISequenceRepository
    {
        private readonly RegieMasterDbContext _context;

        [ExcludeFromCodeCoverage]
        public SequenceRepository(RegieMasterDbContext context)
            : base(context)
        {
            _context = context;
        }

        public Task<PagingResult<SequenceEntity>> GetSequencesBySpectacle(
            long spectacleId,
            SequenceOrderingCriteria criterium = SequenceOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(seq => seq.SequenceSpectacles!.Any(s => s.IdSpectacle == spectacleId), index, count);
        }

        public Task<PagingResult<SequenceEntity>> GetSequencesByName(
            string name,
            SequenceOrderingCriteria criterium = SequenceOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(seq => seq.Name.Contains(name), index, count);
        }


        public async Task<IEnumerable<SequenceEntity>> GetAllAsync(long idSpectacle, int index = 0, int count = 10)
        {

            var query = _context.SequencesSet
                .Where(s => s.SequenceSpectacles!.Any(ss => ss.IdSpectacle == idSpectacle))
                .Include(s => s.SequenceSpectacles)
                .Include(s => s.SequenceScenes)
                .AsQueryable();

            query = query.OrderBy(s =>
                s.SequenceSpectacles
                    .Where(ss => ss.IdSpectacle == idSpectacle)
                    .Select(ss => (int?)ss.Place)
                    .FirstOrDefault() ?? int.MaxValue);

            if (index >= 0 && count > 0)
            {
                query = query.Skip(index * count).Take(count);
            }

            return await query.ToListAsync();
        }

        public async Task<SequenceEntity?> GetByIdAsync(long id)
        {
            return await _context.SequencesSet
                .Include(s => s.SequenceSpectacles)
                .Include(s => s.SequenceScenes)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        /// <summary>
        /// Mathod to add the SequenceEntity, we need to create a SequenceSpectacle right after that
        /// </summary>
        /// <param name="spectacleId"> the Id of the spectacle</param>
        /// <param name="name"> the name of the Sequence</param>
        /// <param name="dateCreation">the date of creation of the Sequence</param>
        /// <param name="dateLastModif">the date of the last modification of the Sequence</param>
        /// <returns>the SequenceEntity created</returns>
        public async Task<SequenceEntity> AddAsync(long spectacleId, string name, DateOnly dateCreation, DateOnly dateLastModif)
        {
            var sequence = new SequenceEntity
            {
                Name = name,
                DateCreation = dateCreation,
                DateLastModification = dateLastModif
            };

            await _context.SequencesSet.AddAsync(sequence);
            return sequence;
        }

        public async Task<SequenceEntity> UpdateAsync(long id, string name, DateOnly dateCreation, DateOnly dateLastModif)
        {
            var sequence = await _context.SequencesSet.FindAsync(id);
            if (sequence != null)
            {
                sequence.Name = name;
                sequence.DateCreation = dateCreation;
                sequence.DateLastModification = dateLastModif;
            }
            return sequence!;
        }

        public async Task DeleteAsync(long id)
        {
            var sequence = await _context.SequencesSet.FindAsync(id);
            if (sequence != null)
            {
                _context.SequencesSet.Remove(sequence);
            }
        }

        public async Task UpdateOrder(long id, int newOrder)
        {
            var sequence = await _context.SequenceSpectaclesSet.FindAsync(id);
            if (sequence != null)
            {
                sequence.Place = newOrder;
            }
        }
    }
}
