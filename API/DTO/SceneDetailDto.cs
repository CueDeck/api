using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class SceneDetailChannelDto
    {
        public long ChannelId { get; set; }
        public string ChannelType { get; set; } = string.Empty;
        public int NumChannel { get; set; }
        public int Value { get; set; }
        public int Address { get; set; }
        public bool IsTechnical { get; set; }
        public string ModeName { get; set; } = string.Empty;
        public string FixtureName { get; set; } = string.Empty;
    }

    public class SceneDetailDto
    {
        public long SceneId { get; set; }
        public string? Name { get; set; }
        public IEnumerable<SceneDetailChannelDto> Channels { get; set; } = new List<SceneDetailChannelDto>();
    }
}
