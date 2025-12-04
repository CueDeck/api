using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class ConfigurationEntity
    {
        public int Value { get; set; }

        //Foreign key
        public long IdScene { get; set; }

        public long IdChannel { get; set; }
    }
}
