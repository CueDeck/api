using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SequenceModel
    {
        public long Id { get; private init; }

        public string Name { get; set; }

        public DateOnly DateCreation { get; set; }

        public DateOnly DateLastModification { get; set; }

        public long IdSpectacle { get; private init; }

        // HashSet

    }
}
