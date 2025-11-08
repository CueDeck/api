using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class SceneSequenceEntity
    {
        public int Position { get; set; }

        public long SceneId { get; set; }

        public long SequenceId { get; set; }

        public SceneEntity Scene { get; set; } = null!;

        public SequenceEntity Sequence { get; set; } = null!;
    }
}
