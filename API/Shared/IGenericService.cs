using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public interface IGenericService<TInput, TOutput> where TInput : class where TOutput : class
    {
        public Task<PagingResult<TOutput>> GetAll(int index = 0, int count = 1);
        public Task<TOutput?> GetById(params object[] id);
        public Task<TOutput?> Insert(TInput t);
        public Task<TOutput?> Update(object id, TInput t);
        public Task<bool> Delete(object id);
    }

    public interface IGenericRespository<T> : IGenericService<T, T> where T : class
    {

    }
}
