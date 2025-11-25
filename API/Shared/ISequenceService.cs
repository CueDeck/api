using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public interface ISequenceService<TInput, TOuput> : IGenericService<TInput, TOuput>
        where TInput : class
        where TOuput : class
    {

    }
}
