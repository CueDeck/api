using ContextLib;
using Entities;
using Shared;
using Shared.InterfaceRepository;
using Shared.OrderingCriteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class SequenceRepository
    : GenericRepository<SequenceEntity>, ISequenceRepository
    {
        public SequenceRepository(RegieMasterContext context)
            : base(context)
        {
        }

        public Task<PagingResult<SequenceEntity>> GetAllSequences(
            SequenceOrderingCriteria criterium = SequenceOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return GetAll(index, count);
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
    }
}
