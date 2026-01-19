using Shared;
using DTO;

namespace RegieMaster.Services.Interfaces
{
    public interface ISequenceService : IGenericService<SequenceDto, SequenceDto>
    {
        Task<long> GetCount(long idSpectacle);
        Task<long> AddSceneToSequence(long idSpectacle, long idSequence);
        Task<bool> RemoveSceneFromSequence(long idscene);
        Task UpdateSequenceOrder(long idSequence, List<long> orderedIds);
    }
}
