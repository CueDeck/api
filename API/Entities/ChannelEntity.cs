using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class ChannelEntity
    {
        /// <summary>
        /// Foreign Key to Fixture
        /// </summary>
        public long FixtureId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int NumChannel { get; set; }
        /// <summary>
        /// 
        /// </summary>
        
        public int Value { get; set; }

        public ChannelType Type { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool IsTechnical { get; set; }

        /// <summary>
        /// Navigation Property to Fixture : Many to One
        /// </summary>
        public FixtureEntity Fixture { get; set; } = null!;

        public ICollection<ConfigEntity> Configs { get; set; } = new List<ConfigEntity>();
    }
}
