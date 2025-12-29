using DTO;

namespace Dto.Tests
{
    public class FixtureTests
    {
        [Fact]
        public void ManufacturerProperty_ReturnsEmptyString_ByDefault()
        {
            var fixtureDto = new FixtureDto();
            Assert.Equal(string.Empty, fixtureDto.Manufacturer);
        }

        [Fact]
        public void ReferenceProperty_ReturnsEmptyString_ByDefault()
        {
            var fixtureDto = new FixtureDto();
            Assert.Equal(string.Empty, fixtureDto.Reference);
        }
    }
}
