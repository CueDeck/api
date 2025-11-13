using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public interface IService<T>
    {
        public Task<IEnumerable<T>> GetAsync(int index, int count, SortCriteria criteria);
        public Task<T> Insert(T t);
        public Task<T> Update(int id, T t);
        public Task<bool> Delete(int id);
    }
}
