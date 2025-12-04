using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class SceneSpectacleFixtureEntity
    {
        //Foreign Keys
        public long IdSpectacleFixture { get; set; }

        public long IdScene { get; set; }
    }
}
