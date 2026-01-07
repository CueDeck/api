using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class SequenceSpectacleEntity
    {
        public long Id {  get; set; }

        public int Place {  get; set; }

        // Foreign Keys
        public required SequenceEntity sequence { get; set; }    
        public required SpectacleEntity spectacle { get; set; }
    }
}
