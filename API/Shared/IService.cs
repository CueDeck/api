using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public interface IService<T>
    {
        Task<IEnumerable<T>> GetAsync();

    }
}
