using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using RegieMaster.Services.Interfaces;
using RegieMaster_API.Controllers;
using Shared;
using Microsoft.AspNetCore.Http;
using System.Collections.ObjectModel;
using Xunit;

namespace UnitTest
{
    public class FixtureControllerTest
    {
        private readonly Mock<IFixtureService> _mockService;
        private readonly Mock<ILogger<FixtureController>> _mockLogger;
        private readonly FixtureController _controller;

        public FixtureControllerTest()
        {
            _mockService = new Mock<IFixtureService>();
            _mockLogger = new Mock<ILogger<FixtureController>>();
            _controller = new FixtureController(_mockService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetFixtures_ReturnsOkResult_WithPagingResult()
        {
            var pagingResult = new PagingResult<FixtureDto>
            {
                Items = new List<FixtureDto> { new FixtureDto { Id = 1, Name = "F1" } },
                TotalCount = 1
            };
            _mockService.Setup(s => s.GetAll(It.IsAny<long>(), 0, 10))
                .ReturnsAsync(pagingResult);

            var result = await _controller.GetFixtures(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(pagingResult, okResult.Value);
        }

        [Fact]
        public async Task GetFixtureById_ReturnsOkResult_WhenFound()
        {
            var dto = new FixtureDto { Id = 1, Name = "F1" };
            _mockService.Setup(s => s.GetById(1)).ReturnsAsync(dto);

            var result = await _controller.GetFixtureById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(dto, okResult.Value);
        }

        [Fact]
        public async Task PutFixture_ReturnsBadRequest_OnArgumentException()
        {
            var dto = new FixtureDto { Id = 1 };
            _mockService.Setup(s => s.Update(It.IsAny<long>(), It.IsAny<FixtureDto>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.PutFixture(1, dto);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task GetFixtureById_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.GetById(1)).ReturnsAsync((FixtureDto?)null);

            var result = await _controller.GetFixtureById(1);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetFixtureById_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.GetById(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.GetFixtureById(5);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task GetFixtures_ReturnsNotFound_WhenEmpty()
        {
            _mockService.Setup(s => s.GetAll(It.IsAny<long>(), 0, 10)).ReturnsAsync(new PagingResult<FixtureDto> { Items = new List<FixtureDto>(), TotalCount = 0 });

            var result = await _controller.GetFixtures(1);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetFixtures_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.GetAll(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.GetFixtures(1);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task GetFixtures_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.GetAll(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync((PagingResult<FixtureDto>?)null);

            var result = await _controller.GetFixtures(1);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task PutFixture_ReturnsNotFound_WhenResultNull()
        {
            var dto = new FixtureDto { Id = 5 };
            _mockService.Setup(s => s.Update(5, dto)).ReturnsAsync((FixtureDto?)null);

            var result = await _controller.PutFixture(5, dto);
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteFixture_ReturnsNotFound_WhenFalse()
        {
            _mockService.Setup(s => s.Delete(2)).ReturnsAsync(false);

            var result = await _controller.DeleteFixture(2);
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetModesForFixture_ReturnsNotFound_WhenMissing()
        {
            _mockService.Setup(s => s.GetById(9)).ReturnsAsync((FixtureDto?)null);

            var result = await _controller.GetModesForFixture(9);
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetFixturesByScene_ReturnsOk()
        {
            var list = new List<FixtureDto> { new FixtureDto { Id = 1 } };
            _mockService.Setup(s => s.GetFixturesByScene(3)).ReturnsAsync(list);

            var result = await _controller.GetFixturesByScene(3);
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(list, ok.Value);
        }

        [Fact]
        public async Task GetUnusedFixtures_ReturnsOk()
        {
            var list = new List<FixtureDto>();
            _mockService.Setup(s => s.GetUnusedFixtures(1, 2)).ReturnsAsync(list);

            var result = await _controller.GetUnusedFixtures(1, 2);
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetConfigurationsForFixture_ReturnsOk_WhenPresent()
        {
            var configs = new List<SceneDetailChannelDto> { new SceneDetailChannelDto { ChannelId = 1, Value = 2 } };
            _mockService.Setup(s => s.GetConfig(7)).ReturnsAsync(configs);

            var result = await _controller.getConfigurationsForFixture(7);
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(configs, ok.Value);
        }

        [Fact]
        public async Task GetConfigurationsForFixture_ReturnsNotFound_OnArgumentException()
        {
            _mockService.Setup(s => s.GetConfig(8)).ThrowsAsync(new ArgumentException());

            var result = await _controller.getConfigurationsForFixture(8);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task UpdateConfiguration_ReturnsOk_WhenTrue()
        {
            _mockService.Setup(s => s.UpdateConfigs(10, It.IsAny<IEnumerable<ChannelUpdateConfigDto>>())).ReturnsAsync(true);

            var result = await _controller.UpdateConfiguration(10, new List<ChannelUpdateConfigDto>());
            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task UpdateConfiguration_ReturnsNotFound_WhenFalse()
        {
            _mockService.Setup(s => s.UpdateConfigs(11, It.IsAny<IEnumerable<ChannelUpdateConfigDto>>())).ReturnsAsync(false);

            var result = await _controller.UpdateConfiguration(11, new List<ChannelUpdateConfigDto>());
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task UpdateConfiguration_ReturnsNotModified_OnException()
        {
            _mockService.Setup(s => s.UpdateConfigs(12, It.IsAny<IEnumerable<ChannelUpdateConfigDto>>())).ThrowsAsync(new System.Exception("err"));

            var result = await _controller.UpdateConfiguration(12, new List<ChannelUpdateConfigDto>());
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(StatusCodes.Status304NotModified, obj.StatusCode);
        }

        [Fact]
        public async Task GetChannelTypes_ReturnsOk()
        {
            var types = new List<string> { "A" };
            _mockService.Setup(s => s.GetChannelType()).Returns(types);

            var task = await _controller.GetChannelTypes();
            var ok = Assert.IsType<OkObjectResult>(task);
            Assert.Same(types, ok.Value);
        }

        [Fact]
        public async Task GetChannelTypes_ReturnsNotFound_OnException()
        {
            _mockService.Setup(s => s.GetChannelType()).Throws(new System.Exception());

            var task = await _controller.GetChannelTypes();
            Assert.IsType<NotFoundResult>(task);
        }

        [Fact]
        public async Task PostFixture_ReturnsCreated_WhenSuccessful()
        {
            var input = new FixtureDto { Id = 0, Name = "New" };
            var output = new FixtureDto { Id = 1, Name = "New" };
            
            _mockService.Setup(s => s.Insert(It.IsAny<long?>(), input)).ReturnsAsync(output);

            var result = await _controller.PostFixture(1, input);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal("GetFixtures", createdResult.ActionName);
            Assert.Equal(output, createdResult.Value);
        }

        [Fact]
        public async Task PostFixture_ReturnsBadRequest_WhenResultNull()
        {
            var input = new FixtureDto { Id = 99 }; 
            _mockService.Setup(s => s.Insert(It.IsAny<long?>(), input)).ReturnsAsync((FixtureDto?)null);

            var result = await _controller.PostFixture(1, input);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task PostFixture_ReturnsBadRequest_OnArgumentException()
        {
            var input = new FixtureDto { Id = 0 };
            _mockService.Setup(s => s.Insert(It.IsAny<long?>(), It.IsAny<FixtureDto>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.PostFixture(1, input);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task PutFixture_ReturnsOk_WhenSuccessful()
        {
            var dto = new FixtureDto { Id = 1, Name = "Updated" };
            _mockService.Setup(s => s.Update(1, dto)).ReturnsAsync(dto);

            var result = await _controller.PutFixture(1, dto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(dto, okResult.Value);
        }

        [Fact]
        public async Task DeleteFixture_ReturnsOk_WhenSuccessful()
        {
            _mockService.Setup(s => s.Delete(1)).ReturnsAsync(true);

            var result = await _controller.DeleteFixture(1);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task DeleteFixture_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.Delete(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.DeleteFixture(1);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task GetModesForFixture_ReturnsOk_WhenFixtureFound()
        {
            var fixture = new FixtureDto { Id = 1, Elements = new Collection<ElementDto> { new ModeDto { Id = 10 } } };
            _mockService.Setup(s => s.GetById(1)).ReturnsAsync(fixture);

            var result = await _controller.GetModesForFixture(1);

            var okResult = Assert.IsType<OkObjectResult>(result);

            var items = Assert.IsAssignableFrom<IEnumerable<ElementDto>>(okResult.Value);
            Assert.Single(items);
        }

        [Fact]
        public async Task GetFixtureCount_ReturnsOk()
        {
            _mockService.Setup(s => s.GetCount()).ReturnsAsync(5);

            var result = await _controller.GetFixtureCount();

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(5, okResult.Value);
        }

        [Fact]
        public async Task GetFixturesBySpectacle_ReturnsOk()
        {
            var list = new List<FixtureDto>();
            _mockService.Setup(s => s.GetFixturesBySpectacle(10)).ReturnsAsync(list);

            var result = await _controller.GetFixturesBySpectacle(10);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Same(list, okResult.Value);
        }
    }
}
