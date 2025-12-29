using DTO;

namespace Dto.Tests
{
    public class ContainerTests
    {
        [Fact]
        public void NameProperty_ReturnsEmptyString_ByDefault()
        {
            var containerDto = new FixtureDto();
            Assert.Equal(string.Empty, containerDto.Name);
        }
    }
}
