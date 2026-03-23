using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    // Primary Key: (IdUser, IdSpectacle)
    public class UserSpectacleEntity
    {
        //Foreign Keys
        [ExcludeFromCodeCoverage]
        public long IdUser { get; set; }
        [ExcludeFromCodeCoverage]
        public long IdSpectacle { get; set; }
    }
}
