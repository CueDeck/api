using Entities;
using Shared;

namespace Repositories.Interfaces
{
    public interface ISequenceSceneRepository : IGenericRepository<SequenceSceneEntity>
    {
        Task AddSceneToSequenceAsync(long sequenceId, long sceneId, int classify);
        Task RemoveSceneFromSequenceAsync(long sequenceId, long sceneId);
    }
}
