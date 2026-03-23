using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RegieMaster_API.Controllers;
using RegieMaster.Services.Interfaces;
using Shared;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Xunit;

namespace UnitTest
{
    public class SpectacleControllerTest
    {
        private readonly Mock<ISpectacleService> _mockService;
        private readonly Mock<ILogger<SpectacleController>> _mockLogger;
        private readonly SpectacleController _controller;

        public SpectacleControllerTest()
        {
            _mockService = new Mock<ISpectacleService>();
            _mockLogger = new Mock<ILogger<SpectacleController>>();
            _controller = new SpectacleController(_mockService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetSpectacle_ReturnsOk_WhenServiceReturns()
        {
            var pager = new PagingResult<SpectacleDto> { Items = new List<SpectacleDto> { new SpectacleDto { Id = 1 } }, TotalCount = 1 };
            _mockService.Setup(s => s.GetAll(1, 0, 10)).ReturnsAsync(pager);

            var result = await _controller.GetSpectacle(1, 0, 10, "ById");

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetSpectacleById_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.GetById(5)).ReturnsAsync((SpectacleDto)null);

            var result = await _controller.GetSpectacleById(5);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetSpectacleById_ReturnsOk_WhenFound()
        {
            _mockService.Setup(s => s.GetById(6)).ReturnsAsync(new SpectacleDto { Id = 6 });

            var result = await _controller.GetSpectacleById(6);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task PostSpectacle_ReturnsBadRequest_WhenServiceReturnsNull()
        {
            _mockService.Setup(s => s.Insert(null, It.IsAny<SpectacleDto>())).ReturnsAsync((SpectacleDto)null);

            var result = await _controller.PostSpectacle(null, new SpectacleDto { Id = 1 });

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task PostSpectacle_ReturnsCreated_WhenInserted()
        {
            var dto = new SpectacleDto { Id = 0, Name = "X" };
            var created = new SpectacleDto { Id = 10, Name = "X" };
            _mockService.Setup(s => s.Insert(null, dto)).ReturnsAsync(created);

            var result = await _controller.PostSpectacle(null, dto);

            Assert.IsType<CreatedAtActionResult>(result);
        }

        [Fact]
        public async Task PostFixtureToSpectacle_ReturnsBadRequest_WhenIdModeZero()
        {
            var result = await _controller.PostFixtureToSpectacle(1, 0, 1);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task PostFixtureToSpectacle_ReturnsCreated_WhenServiceSucceeds()
        {
            _mockService.Setup(s => s.InsertSpectacleFixture(2, 3, 4)).ReturnsAsync(new Entities.SpectacleFixtureEntity { IdSpectacle = 2, IdMode = 3, Address = 4 });

            var result = await _controller.PostFixtureToSpectacle(2, 3, 4);

            Assert.IsType<CreatedAtActionResult>(result);
        }

        [Fact]
        public async Task UpdateSpectacleOrderByRoute_ReturnsBadRequest_ForInvalidBody()
        {
            using var doc = JsonDocument.Parse("{ \"wrong\": 123 }");
            var result = await _controller.UpdateSpectacleOrderByRoute(1, doc.RootElement);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateSpectacleOrderByRoute_ReturnsOk_ForArrayBody()
        {
            using var doc = JsonDocument.Parse("[1,2,3]");
            _mockService.Setup(s => s.UpdateSpectacleOrder(1, It.IsAny<List<long>>())).Returns(Task.CompletedTask);

            var result = await _controller.UpdateSpectacleOrderByRoute(1, doc.RootElement);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task GetSpectacle_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.GetAll(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).ThrowsAsync(new ArgumentException("bad"));

            var result = await _controller.GetSpectacle(1, -1, 0, "ById");

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task GetSpectacleCount_ReturnsServerError_OnException()
        {
            _mockService.Setup(s => s.GetCount(It.IsAny<long>())).ThrowsAsync(new Exception("boom"));

            var result = await _controller.GetSpectacleCount(null);

            Assert.IsType<ObjectResult>(result);
        }

        [Fact]
        public async Task DeleteSpectacle_ReturnsNotFound_WhenServiceFalse()
        {
            _mockService.Setup(s => s.Delete(5)).ReturnsAsync(false);

            var result = await _controller.DeleteSpectacle(5);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteFixtureFromSpectacleById_ReturnsNotFound_WhenServiceFalse()
        {
            _mockService.Setup(s => s.DeleteSpectacleFixture(10)).ReturnsAsync(false);

            var result = await _controller.DeleteFixtureFromSpectacleById(10);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task PostFixtureToSpectacle_ReturnsNotFound_WhenServiceThrowsInvalidDataException()
        {
            _mockService.Setup(s => s.InsertSpectacleFixture(2, 3, 4)).ThrowsAsync(new InvalidDataException("not found"));

            var result = await _controller.PostFixtureToSpectacle(2, 3, 4);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task UpdateSpectacleOrderByRoute_AcceptsNumericStrings()
        {
            using var doc = JsonDocument.Parse("[\"1\", \"2\"]");
            _mockService.Setup(s => s.UpdateSpectacleOrder(1, It.IsAny<List<long>>())).Returns(Task.CompletedTask);

            var result = await _controller.UpdateSpectacleOrderByRoute(1, doc.RootElement);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task UpdateSpectacleOrderByRoute_ReturnsBadRequest_ForInvalidArrayElement()
        {
            using var doc = JsonDocument.Parse("[true, 2]");

            var result = await _controller.UpdateSpectacleOrderByRoute(1, doc.RootElement);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GetSpectacleById_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.GetById(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.GetSpectacleById(5);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task PostSpectacle_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.Insert(It.IsAny<long?>(), It.IsAny<SpectacleDto>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.PostSpectacle(null, new SpectacleDto());

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task PutSpectacle_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.Update(It.IsAny<long>(), It.IsAny<SpectacleDto>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.PutSpectacle(1, new SpectacleDto());

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task DeleteSpectacle_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.Delete(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.DeleteSpectacle(1);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task PostFixtureToSpectacle_ReturnsBadRequest_OnException()
        {
            _mockService.Setup(s => s.InsertSpectacleFixture(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>())).ThrowsAsync(new Exception("boom"));

            var result = await _controller.PostFixtureToSpectacle(1, 2, 3);

            var obj = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, obj.StatusCode);
            Assert.Equal("Bad content.", obj.Value);
        }

        [Fact]
        public async Task DeleteFixtureFromSpectacleById_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.DeleteSpectacleFixture(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.DeleteFixtureFromSpectacleById(1);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task UpdateSpectacleOrderByRoute_ReturnsBadRequest_OnInvalidDataException()
        {
            using var doc = JsonDocument.Parse("[1,2]");
            _mockService.Setup(s => s.UpdateSpectacleOrder(It.IsAny<long>(), It.IsAny<List<long>>())).ThrowsAsync(new InvalidDataException("bad"));

            var result = await _controller.UpdateSpectacleOrderByRoute(1, doc.RootElement);

            var obj = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, obj.StatusCode);
            Assert.Equal("bad", obj.Value);
        }

        [Fact]
        public async Task UpdateSpectacleOrderByRoute_ReturnsBadRequest_OnException()
        {
            using var doc = JsonDocument.Parse("[1,2]");
            _mockService.Setup(s => s.UpdateSpectacleOrder(It.IsAny<long>(), It.IsAny<List<long>>())).ThrowsAsync(new Exception("boom"));

            var result = await _controller.UpdateSpectacleOrderByRoute(1, doc.RootElement);

            var obj = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, obj.StatusCode);
            Assert.Equal("Bad content.", obj.Value);
        }
    }
}

