using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    // Primary Key: (IdSequence, IdScene)
    public class SequenceSceneEntity
    {
        public int Classify { get; set; }

        //Foreign Keys
        public long IdSequence { get; set; }

        public long IdScene { get; set; }
    }
}
