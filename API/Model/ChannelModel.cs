using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ChannelModel
    {
        public int IdFixture { get; set; }
        public int numCanal { get; set; }
        public int Value { get; set; }
        public ChannelType Type { get; set; }
        public bool IsTechnical { get; set; }
    }
}
