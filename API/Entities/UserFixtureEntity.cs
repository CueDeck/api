using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    // Primary Key: (IdUser, IdFixture)
    public class UserFixtureEntity
    {
        //Foreign key
        [ExcludeFromCodeCoverage]
        public long IdUser { get; set; }
        [ExcludeFromCodeCoverage]
        public long IdFixture { get; set; }
    }
}
