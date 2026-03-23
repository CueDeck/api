using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class SequenceSpectacleEntity
    {
        [ExcludeFromCodeCoverage]
        public long Id {  get; set; }

        public int Place {  get; set; }

        // Foreign Keys
        public long IdSequence { get; set; }
        public long IdSpectacle { get; set; }

        // Navigation Properties
        public SequenceEntity Sequence { get; set; } = null!;
        public SpectacleEntity Spectacle { get; set; } = null!;
    }
}
