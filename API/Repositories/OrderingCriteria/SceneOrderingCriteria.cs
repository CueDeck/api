using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.OrderingCriteria
{
    public enum SceneOrderingCriteria
    {
        None = 0,
        ByName,
        ByNameDescending,
        ByDate,
        ByDateDescending,
        ByTime,
        ByTimeDescending,
        ById,
        ByIdDescending
    }
}
