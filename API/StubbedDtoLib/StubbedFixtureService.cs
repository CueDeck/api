using DTO;
using Shared;

namespace StubbedDtoLib
{
    public class StubbedFixtureService : IService<FixtureDTO>
    {
        private IEnumerable<FixtureDTO> _fixtures;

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

        public Task<IEnumerable<FixtureDTO>> GetAsync()
            => Task.FromResult(_fixtures);
    }
}
