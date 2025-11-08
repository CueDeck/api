using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class FixtureEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Model { get; set; }
        public string Brand { get; set; }
        public int AddressDep { get; set; }
        public List<ChannelEntity> Channels { get; set; } = new List<ChannelEntity>();
    }
}
