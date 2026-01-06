using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.OrderingCriteria
{
    public enum UserOrderingCriteria
    {
        None = 0,
        ByUsername,
        ByUsernameDescending,
        ByEmail,
        ByEmailDescending,
        ById,
        ByIdDescending
    }
}
