using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class ChannelEntity
    {
        public int Id { get; set; }
        public int NumChannel { get; set; }
        public int Value { get; set; }
        public ChannelType Type { get; set; }
        public bool Technical { get; set; }
    }
}
