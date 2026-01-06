using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.OrderingCriteria
{
    public enum SequenceOrderingCriteria
    {
        None = 0,
        ByName,
        ByNameDescending,
        ByCreatedDate,
        ByCreatedDateDescending,
        ByLastModificationDate,
        ByLastModificationDateDescending,
        ById,
        ByIdDescending
    }
}
