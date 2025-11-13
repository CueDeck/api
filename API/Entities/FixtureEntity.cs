using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class FixtureEntity
    {
         /// <summary>
        /// 
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string? Name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public required string Reference { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public required string Manufacturer { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int StartingAddress { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ICollection<ChannelEntity> Channels { get; set; } = new List<ChannelEntity>();


        public ICollection<UserEntity> Users { get; set; } = new List<UserEntity>();
    }
}
