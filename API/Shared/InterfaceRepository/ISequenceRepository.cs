using Entities;
using Shared.OrderingCriteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.InterfaceRepository
{
    public interface ISequenceRepository : IGenericRepository<SequenceEntity>
    {
        Task<PagingResult<SequenceEntity>> GetAllSequences(
            SequenceOrderingCriteria criterium = SequenceOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<SequenceEntity>> GetSequencesBySpectacle(
            long spectacleId,
            SequenceOrderingCriteria criterium = SequenceOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<SequenceEntity>> GetSequencesByName(
            string name,
            SequenceOrderingCriteria criterium = SequenceOrderingCriteria.None,
            int index = 0,
            int count = 10);
    }
}
