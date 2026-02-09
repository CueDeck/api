using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;
using Shared;
using System.Diagnostics.CodeAnalysis;

namespace Repositories
{
    public class SequenceSceneRepository
        : GenericRepository<SequenceSceneEntity>, ISequenceSceneRepository
    {
        private readonly RegieMasterDbContext _context;

        [ExcludeFromCodeCoverage]
        public SequenceSceneRepository(RegieMasterDbContext context)
            : base(context)
        {
            _context = context;
        }

        public async Task AddSceneToSequenceAsync(long sequenceId, long sceneId, int classify)
        {
            var sequenceScene = new SequenceSceneEntity
            {
                IdSequence = sequenceId,
                IdScene = sceneId,
                Classify = classify
            };

            await _context.SequenceScenesSet.AddAsync(sequenceScene);
        }

        public async Task<bool> RemoveSceneFromSequenceAsync(long sceneId)
        {
            var sequenceScene = await _context.SequenceScenesSet
                .FirstOrDefaultAsync(ss => ss.Id == sceneId);

            if (sequenceScene is null)
            {
                return false;
            }
            _context.SequenceScenesSet.Remove(sequenceScene);
            return true;
        }
    }
}
