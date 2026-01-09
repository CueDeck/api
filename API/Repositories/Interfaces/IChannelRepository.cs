using Entities;
using Shared;
using Shared.OrderingCriteria;


namespace Repositories.Interfaces
{
    public interface IChannelRepository : IGenericRepository<ChannelEntity>
    {
        /*Task<PagingResult<ChannelEntity>> GetAllChannels(
            ChannelOrderingCriteria criterium = ChannelOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<ChannelEntity>> GetChannelsByMode(
            long modeId,
            ChannelOrderingCriteria criterium = ChannelOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<ChannelEntity>> GetChannelsByScene(
            long sceneId,
            ChannelOrderingCriteria criterium = ChannelOrderingCriteria.None,
            int index = 0,
            int count = 10);*/
    }
}
