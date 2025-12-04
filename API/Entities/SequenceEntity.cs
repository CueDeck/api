using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class SequenceEntity
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public DateOnly DateCreation { get; set; }

        public DateOnly DateLastModification { get; set; }

        //Foreign Keys
        public long IdSpectacle { get; set; }
    }
}
