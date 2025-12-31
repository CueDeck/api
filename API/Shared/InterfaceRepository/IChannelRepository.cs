using Entities;
using Shared.OrderingCriteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.InterfaceRepository
{
    public interface IChannelRepository : IGenericRepository<ChannelEntity>
    {
        Task<PagingResult<ChannelEntity>> GetAllChannels(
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
            int count = 10);
    }
}
