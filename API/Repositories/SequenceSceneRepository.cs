using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;
using Shared;

namespace Repositories
{
    public class SequenceSceneRepository
        : GenericRepository<SequenceSceneEntity>, ISequenceSceneRepository
    {
        private readonly RegieMasterDbContext _context;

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

        public async Task RemoveSceneFromSequenceAsync(long sequenceId, long sceneId)
        {
            var sequenceScene = await _context.SequenceScenesSet
                .FirstOrDefaultAsync(ss => ss.IdSequence == sequenceId && ss.IdScene == sceneId);

            if (sequenceScene != null)
            {
                _context.SequenceScenesSet.Remove(sequenceScene);
            }
        }
    }
}
