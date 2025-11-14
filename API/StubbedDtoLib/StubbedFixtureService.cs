using DTO;
using Shared;


namespace StubbedDtoLib
{
    public class StubbedFixtureService : IService<FixtureDTO>
    {
        private List<FixtureDTO> _fixtures;

        public StubbedFixtureService()
        {

            _fixtures =
            [
                new (1, "Fixture One", "Manufacturer A", "Ref001", 15, [
                    new ChannelDTO(1, 0, 1, false, ChannelTypeDTO.BLUE),
                    new ChannelDTO(2, 50, 2, false, ChannelTypeDTO.RED)
                    ]),
                new (2, "Fixture Two", "Manufacturer B", "Ref002", 200, []),
                new (3, "Fixture Three", "Manufacturer C", "Ref003", 256, [
                    new ChannelDTO(1, 255, 1, false, ChannelTypeDTO.GREEN),
                    ])
            ];

        }

        private IEnumerable<FixtureDTO> CriteriaToOrderBy(IEnumerable<FixtureDTO> fixtures, string criteria)
        {
            switch (criteria)
            {
                case "ById":
                    return fixtures.OrderBy(item => item.Id);
                case "ByName":
                    return fixtures.OrderBy(item => item.Name);
                default:
                    return fixtures.OrderBy(item => item.Id);
            }
        }

        public Task<IEnumerable<FixtureDTO>> GetAsync(int index, int count, string criteria)
        {
            var orderingItem = CriteriaToOrderBy(_fixtures, criteria);
            var paginateResult = new PagingResult<FixtureDTO> 
            { 
                TotalCount = _fixtures.Count(),
                CountPerPage = count,
                PageIndex = index,
                Items = orderingItem.Skip(index * count).Take(count).ToList()
            };
            return Task.FromResult(paginateResult.Items);
        }

        private int _lastId = 3;

        public Task<FixtureDTO?> Insert(FixtureDTO fixture)
        {
            if (fixture.Id != 0) return Task.FromResult<FixtureDTO?>(null);
            fixture.Id = ++_lastId;
            _fixtures.Add(fixture);
            return Task.FromResult<FixtureDTO?>(fixture);
        }

        public Task<FixtureDTO?> Update(int id, FixtureDTO fixture)
        {
            var fixtureToUpdate = _fixtures.SingleOrDefault(f => f.Id == id);
            if (fixtureToUpdate == null) return Task.FromResult<FixtureDTO?>(null);
            fixtureToUpdate.Name = fixture.Name;
            fixtureToUpdate.Manufacturer = fixture.Manufacturer;
            fixtureToUpdate.Reference = fixture.Reference;
            fixtureToUpdate.StartingAddress = fixture.StartingAddress;
            fixtureToUpdate.Channels = fixture.Channels;
            return Task.FromResult<FixtureDTO?>(fixtureToUpdate);
        }

        public Task<bool> Delete(int id)
        {
            var fixtureToDelete = _fixtures.SingleOrDefault(f => f.Id == id);
            return Task.FromResult(fixtureToDelete != null && _fixtures.Remove(fixtureToDelete));
        }
    }
}



