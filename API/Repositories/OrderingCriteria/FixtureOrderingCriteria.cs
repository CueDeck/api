using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.OrderingCriteria
{
    public enum FixtureOrderingCriteria
    {
        None = 0,
        ByName,
        ByNameDescending,
        ByManufacturer,
        ByManufacturerDescending,
        ById,
        ByIdDescending
    }
}
