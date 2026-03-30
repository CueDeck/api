using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;

namespace Entities
{
    // Primary Key: (IdScene, IdChannel)
    public class ConfigurationEntity
    {
        [ExcludeFromCodeCoverage]
        public long Id { get; set; }

        [ExcludeFromCodeCoverage]
        public int Value { get; set; }

        //Foreign key
        [ExcludeFromCodeCoverage]
        public long IdScene { get; set; }

        [ExcludeFromCodeCoverage]
        public long IdChannel { get; set; }
        
        [ExcludeFromCodeCoverage]
        public long IdSpectacleFixture { get; set; }
    }
}
