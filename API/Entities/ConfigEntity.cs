using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class ConfigEntity
    {
        public int Value { get; set; }

        public long SceneId { get; set; }

        public long ChannelId { get; set; }

        public SceneEntity Scene { get; set; } = null!;

        public ChannelEntity Channel { get; set; } = null!;
    }
}
