using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    // Primary Key: (IdUser, IdSpectacle)
    public class UserSpectacleEntity
    {
        //Foreign Keys
        public int IdUser { get; set; }

        public long IdSpectacle { get; set; }
    }
}
