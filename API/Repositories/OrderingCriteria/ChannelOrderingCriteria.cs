using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.OrderingCriteria
{
    public enum ChannelOrderingCriteria
    {
        None = 0,
        ByNumChannel,
        ByNumChannelDescending,
        ById,
        ByIdDescending
    }
}
