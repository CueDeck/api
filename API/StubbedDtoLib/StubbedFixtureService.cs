using DTO;
using Shared;

namespace StubbedDtoLib
{
    public class StubbedFixtureService : IService<FixtureDTO>
    {
        private IEnumerable<FixtureDTO> _fixtures;

        public StubbedFixtureService()
        {
            _fixtures = new List<FixtureDTO>
            {
                new (1, "Fixture One", "Manufacturer A", "Ref001", 15),
                new (2, "Fixture Two", "Manufacturer B", "Ref002", 200),
                new (3, "Fixture Three", "Manufacturer C", "Ref003", 256)
            };
        }

        public Task<IEnumerable<FixtureDTO>> GetAsync()
            => Task.FromResult(_fixtures);
    }
}
