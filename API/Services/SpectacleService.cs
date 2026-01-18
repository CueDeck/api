using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using RegieMaster.Services.Interfaces;
using Shared;

namespace RegieMaster.Services
{
    public class SpectacleService : ISpectacleService
    {
        public Task<bool> Delete(long id)
        {
            throw new NotImplementedException();
        }

        public Task<PagingResult<SpectacleDto>> GetAll(long id, int index = 0, int count = 10)
        {
            throw new NotImplementedException();
        }

        public Task<SpectacleDto?> GetById(long id)
        {
            throw new NotImplementedException();
        }

        public Task<SpectacleDto?> Insert(long? id, SpectacleDto input)
        {
            throw new NotImplementedException();
        }

        public Task<SpectacleDto?> Update(long id, SpectacleDto input)
        {
            throw new NotImplementedException();
        }
    }
}
