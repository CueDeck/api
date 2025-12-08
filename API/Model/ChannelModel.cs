using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ChannelModel
    {
        public long Id { get; private init; }

        public ChannelType Type { get; set; }

        public bool IsTechnical { get; set; }

        public int NumChannel { get; set; }

        public long IdMode { get; private init; }

    }
}
