using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class SpectacleFixtureDto
    {
        public long Id { get; set; }

        public int Address { get; set; }

        public string? Name { get; set; }

        public ModeDto? Mode { get; set; }

    }
}
