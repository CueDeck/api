using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SpectacleFixtureModel
    {
        public long Id { get; private init; }

        public int Address { get; set; }

        public long IdSpectacle { get; private init; }

        public long IdMode { get; private init; }

    }
}
