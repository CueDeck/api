using DTO;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegieMaster.Services
{
    public class SceneService : IGenericService<SceneDto, SceneDto>
    {
        public Task<bool> Delete(long id)
        {
            throw new NotImplementedException();
        }

        public Task<PagingResult<SceneDto>> GetAll(int index = 0, int count = 1)
        {
            throw new NotImplementedException();
        }

        public Task<SceneDto?> GetById(long id)
        {
            throw new NotImplementedException();
        }

        public Task<SceneDto?> Insert(SceneDto input)
        {
            throw new NotImplementedException();
        }

        public Task<SceneDto?> Update(long id, SceneDto input)
        {
            throw new NotImplementedException();
        }
    }
}
