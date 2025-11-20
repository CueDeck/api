using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public interface IService<TInput, TOutput>
    {
        public Task<IEnumerable<TOutput>> GetAsync(int index, int count, string criteria);
        public Task<TOutput?> Insert(TInput t);
        public Task<TOutput?> Update(int id, TInput t);
        public Task<bool> Delete(int id);
    }

    public interface IService<T> : IService<T, T>
    {

    }
}
