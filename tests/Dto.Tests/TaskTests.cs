using DTO;

namespace Dto.Tests
{
    public class TaskTests
    {
        [Fact]
        public void NameProperty_ReturnsEmptyString_ByDefault()
        {
            var taskDto = new TaskDto();
            Assert.Equal(string.Empty, taskDto.Name);
        }
    }
}
