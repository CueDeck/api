using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class FixtureModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Reference { get; set; }
        public string Manufacturer { get; set; }
        public int StartingAddress { get; set; }
        public ICollection<ChannelModel> Channels { get; set; } = new List<ChannelModel>();
    }
}
