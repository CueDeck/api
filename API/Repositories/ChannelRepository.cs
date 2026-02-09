using ContextLib;
using Entities;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class ChannelRepository
    : GenericRepository<ChannelEntity>, IChannelRepository
    {
        [ExcludeFromCodeCoverage]
        public ChannelRepository(RegieMasterDbContext context)
            : base(context)
        {
        }

        public Task<PagingResult<ChannelEntity>> GetAllChannels(
            Expression<Func<ChannelEntity, bool>> predicate,
            ChannelOrderingCriteria criterium = ChannelOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return GetAll(predicate, index, count);
        }

        public Task<PagingResult<ChannelEntity>> GetChannelsByMode(
            long modeId,
            ChannelOrderingCriteria criterium = ChannelOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(c => c.IdMode == modeId, index, count);
        }

        public Task<PagingResult<ChannelEntity>> GetChannelsByScene(
            long sceneId,
            ChannelOrderingCriteria criterium = ChannelOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(c => c.Scenes.Any(s => s.Id == sceneId), index, count);
        }
    }
}
