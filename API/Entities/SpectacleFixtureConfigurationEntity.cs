using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    //Primary Key (IdSpectacleFixture, IdChannel) 
    public class SpectacleFixtureConfigurationEntity
    {
        [ExcludeFromCodeCoverage]
        public int Value { get; set; }

        //Foreign Keys
        [ExcludeFromCodeCoverage]
        public long IdSpectacleFixture { get; set; }

        [ExcludeFromCodeCoverage]
        public long IdChannel {  get; set; }
    }
}
