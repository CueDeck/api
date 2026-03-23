using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    // Primary Key: (Id)
    public class SequenceSceneEntity
    {
        [ExcludeFromCodeCoverage]
        public long Id { get; set; }

        public int Classify { get; set; }

        //Foreign Keys
        public long IdSequence { get; set; }
        public long IdScene { get; set; }


        // Navigation Properties
        public SequenceEntity Sequence { get; set; } = null!;

        public SceneEntity Scene { get; set; } = null!;
    }
}
