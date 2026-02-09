using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChannelUpdateConfigDto
    {
        [ExcludeFromCodeCoverage]
        public long ChannelId { get; set; }
        [ExcludeFromCodeCoverage]
        public int Value { get; set; }
    }
}
