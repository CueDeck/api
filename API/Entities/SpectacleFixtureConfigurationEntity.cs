using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    //Primary Key (IdSpectacleFixture, IdChannel) 
    public class SpectacleFixtureConfigurationEntity
    {
        public int Value { get; set; }

        //Foreign Keys
        public long IdSpectacleFixture { get; set; }

        public long IdChannel {  get; set; }
    }
}
