using Entities;
using Shared;
using Shared.OrderingCriteria;

namespace Repositories.Interfaces
{
    public interface IModeRepository : IGenericRepository<ModeEntity>
    {
        Task<ModeEntity?> GetByIdWithChannels(long id);
    }
}
