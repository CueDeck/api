using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using RegieMaster.Services.Interfaces;
using RegieMaster_API.Controllers;
using Shared;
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
        public async Task GetFixtureById_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.GetById(1)).ReturnsAsync((FixtureDto?)null);

            var result = await _controller.GetFixtureById(1);

            Assert.IsType<NotFoundObjectResult>(result);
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
