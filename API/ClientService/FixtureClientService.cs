using DTO;
using Shared;

namespace ClientService
{
    public class FixtureClientService : IGenericRespository<FixtureDTO>
    {
        private readonly RegieMasterClient _client;

        public FixtureClientService(RegieMasterClient client)
        {
            _client = client;
        }

        public async Task<bool> Delete(object id)
        {
            if (id.GetType() == typeof(int))
            {
                return await _client.DeleteFixture((int)id);
            }
            return false;
        }

        public async Task<PagingResult<FixtureDTO>> GetAll(int index, int count)
        {
            var fixtures = await _client.GetFixture(index, count, "ById");
            var paginateResult = new PagingResult<FixtureDTO>
            {
                TotalCount = fixtures.Count(),
                CountPerPage = count,
                PageIndex = index,
                Items = fixtures.Skip(index * count).Take(count).ToList()
            };
            return await Task.FromResult(paginateResult);
        }

        //A faire
        public Task<FixtureDTO?> GetById(object id)
        {
            throw new NotImplementedException();
        }

        // A faire
        public async Task<FixtureDTO?> Insert(FixtureDTO fixture)
        {
            return await _client.PostFixture(fixture);
        }

        public async Task<FixtureDTO?> Update(object id, FixtureDTO fixture)
        {
            if (id.GetType() == typeof(int))
            {
                return await _client.PutFixture((int)id, fixture);
            }
            return await Task.FromResult<FixtureDTO?>(null);
        }
    }
}
