using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;
using System.Linq.Expressions;

namespace Repositories
{
    public class SequenceRepository
        : GenericRepository<SequenceEntity>, ISequenceRepository
    {
        private readonly RegieMasterContext _context;

        public SequenceRepository(RegieMasterContext context)
            : base(context)
        {
            _context = context;
        }

        public Task<PagingResult<SequenceEntity>> GetAllSequences(
            Expression<Func<SequenceEntity, bool>> predicate,
            SequenceOrderingCriteria criterium = SequenceOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return GetAll(predicate, index, count);
        }

        public Task<PagingResult<SequenceEntity>> GetSequencesBySpectacle(
            long spectacleId,
            SequenceOrderingCriteria criterium = SequenceOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(seq => seq.IdSpectacle == spectacleId, index, count);
        }

        public Task<PagingResult<SequenceEntity>> GetSequencesByName(
            string name,
            SequenceOrderingCriteria criterium = SequenceOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(seq => seq.Name.Contains(name), index, count);
        }


        public async Task<IEnumerable<SequenceEntity>> GetAllAsync()
        {
            return await _context.SequencesSet.ToListAsync();
        }

        public async Task<SequenceEntity?> GetByIdAsync(long id)
        {
            return await _context.SequencesSet
                .Include(s => s.Spectacle)
                .Include(s => s.Scenes)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<SequenceEntity> AddAsync(long spectacleId, string name, DateOnly dateCreation, DateOnly dateLastModif)
        {
            var sequence = new SequenceEntity
            {
                IdSpectacle = spectacleId,
                Name = name,
                DateCreation = dateCreation,
                DateLastModification = dateLastModif
            };

            await _context.SequencesSet.AddAsync(sequence);
            return sequence;
        }

        public async Task UpdateAsync(long id, string name, DateOnly dateCreation, DateOnly dateLastModif)
        {
            var sequence = await _context.SequencesSet.FindAsync(id);
            if (sequence != null)
            {
                sequence.Name = name;
                sequence.DateCreation = dateCreation;
                sequence.DateLastModification = dateLastModif;
            }
        }

        public async Task DeleteAsync(long id)
        {
            var sequence = await _context.SequencesSet.FindAsync(id);
            if (sequence != null)
            {
                _context.SequencesSet.Remove(sequence);
            }
        }
    }
}
