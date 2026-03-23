using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class SequenceSceneDto
    {
        public long IdSequenceScene { get; set; }
        public SceneDto Scene { get; set; } = new SceneDto();
    }
}
