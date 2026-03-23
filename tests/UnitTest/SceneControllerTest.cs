using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using RegieMaster.Services.Interfaces;
using RegieMaster_API.Controllers;
using Shared;
using System;
using Xunit;

namespace UnitTest
{
    public class SceneControllerTest
    {
        private readonly Mock<ISceneService> _mockService;
        private readonly Mock<ILogger<SceneController>> _mockLogger;
        private readonly SceneController _controller;

        public SceneControllerTest()
        {
            _mockService = new Mock<ISceneService>();
            _mockLogger = new Mock<ILogger<SceneController>>();
            _controller = new SceneController(_mockService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetScene_ReturnsOkResult_WithPagingResult()
        {
            var pagingResult = new PagingResult<SceneDto>
            {
                Items = new List<SceneDto> { new SceneDto { Id = 1, Name = "Scene1" } },
                TotalCount = 1
            };
            long filterId = 123;
            _mockService.Setup(s => s.GetAll(filterId, 0, 10))
                .ReturnsAsync(pagingResult);

            var result = await _controller.GetScene(filterId, 0, 10, "ById");

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(pagingResult, okResult.Value);
        }

        [Fact]
        public async Task GetSceneById_ReturnsOkResult_WhenFound()
        {
            var dto = new SceneDto { Id = 1, Name = "Scene1" };
            _mockService.Setup(s => s.GetById(1)).ReturnsAsync(dto);

            var result = await _controller.GetSceneById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(dto, okResult.Value);
        }

        [Fact]
        public async Task GetSceneById_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.GetById(1)).ReturnsAsync((SceneDto?)null);

            var result = await _controller.GetSceneById(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Scene not found.", notFound.Value);
        }

        /*
        [Fact]
        public async Task PostScene_ReturnsCreated_WhenSuccessful()
        {
            var input = new SceneDto { Id = 0, Name = "New" };
            var output = new SceneDto { Id = 1, Name = "New" };
            long? spectId = 10;
            
            _mockService.Setup(s => s.Insert(spectId, input)).ReturnsAsync(output);

            var result = await _controller.PostScene(spectId, input);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal("GetScene", createdResult.ActionName);
            Assert.Equal(output, createdResult.Value);
        }*/

        [Fact]
        public async Task PostScene_ReturnsBadRequest_WhenResultNull()
        {
            var input = new SceneDto { Id = 1, Name = "Fail" }; 
            _mockService.Setup(s => s.Insert(null, input)).ReturnsAsync((SceneDto?)null);

            var result = await _controller.PostScene(null, input);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Scene ID must be 0", badRequest.Value?.ToString());
        }

        [Fact]
        public async Task PutScene_ReturnsOk_WhenSuccessful()
        {
            var dto = new SceneDto { Id = 1, Name = "Updated" };
            _mockService.Setup(s => s.Update(1, dto)).ReturnsAsync(dto);

            var result = await _controller.PutScene(1, dto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(dto, okResult.Value);
        }

        [Fact]
        public async Task PutScene_ReturnsNotFound_WhenResultNull()
        {
            var dto = new SceneDto { Id = 1, Name = "Updated" };
            _mockService.Setup(s => s.Update(1, dto)).ReturnsAsync((SceneDto?)null);

            var result = await _controller.PutScene(1, dto);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Scene not found.", notFound.Value);
        }

        [Fact]
        public async Task GetScene_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.GetAll(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.GetScene(1, 0, 10, "ById");

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task GetSceneById_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.GetById(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.GetSceneById(1);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task PostScene_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.Insert(It.IsAny<long?>(), It.IsAny<SceneDto>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.PostScene(null, new SceneDto());

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task PutScene_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.Update(It.IsAny<long>(), It.IsAny<SceneDto>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.PutScene(1, new SceneDto());

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task DeleteScene_ReturnsOk_WhenSuccessful()
        {
            _mockService.Setup(s => s.Delete(1)).ReturnsAsync(true);

            var result = await _controller.DeleteScene(1);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task DeleteScene_ReturnsNotFound_WhenNotFound()
        {
            _mockService.Setup(s => s.Delete(1)).ReturnsAsync(false);

            var result = await _controller.DeleteScene(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Scene not found.", notFound.Value);
        }

        [Fact]
        public async Task DeleteScene_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.Delete(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.DeleteScene(1);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task AddFixtureToScene_ReturnsOk_WhenSuccessful()
        {
            _mockService.Setup(s => s.AddFixtureToScene(1, 2, 3)).ReturnsAsync(true);

            var result = await _controller.AddFixtureToScene(1, 2, 3);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task AddFixtureToScene_ReturnsNotFound_WhenFalse()
        {
            _mockService.Setup(s => s.AddFixtureToScene(1, 2, 3)).ReturnsAsync(false);

            var result = await _controller.AddFixtureToScene(1, 2, 3);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Contains("Scene or fixture not found", notFound.Value?.ToString());
        }

        [Fact]
        public async Task AddFixtureToScene_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.AddFixtureToScene(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.AddFixtureToScene(1, 2, 3);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task RemoveFixtureFromScene_ReturnsOk_WhenSuccessful()
        {
            _mockService.Setup(s => s.RemoveFixtureFromScene(1, 2)).ReturnsAsync(true);

            var result = await _controller.RemoveFixtureFromScene(1, 2);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task RemoveFixtureFromScene_ReturnsNotFound_WhenFalse()
        {
            _mockService.Setup(s => s.RemoveFixtureFromScene(1, 2)).ReturnsAsync(false);

            var result = await _controller.RemoveFixtureFromScene(1, 2);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Contains("Scene or fixture not found", notFound.Value?.ToString());
        }

        [Fact]
        public async Task RemoveFixtureFromScene_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.RemoveFixtureFromScene(It.IsAny<long>(), It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.RemoveFixtureFromScene(1, 2);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task UpdateChannels_ReturnsOk_WhenSuccessful()
        {
            var configs = new List<ChannelUpdateConfigDto> { new ChannelUpdateConfigDto { ChannelId = 1, Value = 10 } };
            _mockService.Setup(s => s.UpdateChannels(1, configs)).ReturnsAsync(true);

            var result = await _controller.UpdateChannels(1, configs);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task UpdateChannels_ReturnsNotFound_WhenFalse()
        {
            var configs = new List<ChannelUpdateConfigDto> { new ChannelUpdateConfigDto() };
            _mockService.Setup(s => s.UpdateChannels(1, configs)).ReturnsAsync(false);

            var result = await _controller.UpdateChannels(1, configs);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Contains("Scene not found.", notFound.Value?.ToString());
        }

        [Fact]
        public async Task UpdateChannels_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.UpdateChannels(It.IsAny<long>(), It.IsAny<IEnumerable<ChannelUpdateConfigDto>>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.UpdateChannels(1, new List<ChannelUpdateConfigDto>());

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task GetCountBySpectacle_ReturnsOk_WithCount()
        {
            _mockService.Setup(s => s.GetCountBySpectacle(5)).ReturnsAsync(7);

            var result = await _controller.GetCountBySpectacle(5);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(7, ok.Value);
        }

        [Fact]
        public async Task GetCountBySpectacle_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.GetCountBySpectacle(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.GetCountBySpectacle(1);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task GetScenesBySequence_ReturnsOk_WithPagingResult()
        {
            var paging = new PagingResult<SequenceSceneDto> { Items = new List<SequenceSceneDto> { new SequenceSceneDto { IdSequenceScene = 1 } }, TotalCount = 1 };
            _mockService.Setup(s => s.GetBySequence(2, 0, 10)).ReturnsAsync(paging);

            var result = await _controller.GetScenesBySequence(2, 0, 10);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(paging, ok.Value);
        }

        [Fact]
        public async Task GetScenesBySequence_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.GetBySequence(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.GetScenesBySequence(1, 0, 10);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task GetSceneDetail_ReturnsOk_WhenFound()
        {
            var detail = new SceneDetailDto { SceneId = 1, Name = "D" };
            _mockService.Setup(s => s.GetDetail(1)).ReturnsAsync(detail);

            var result = await _controller.GetSceneDetail(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(detail, ok.Value);
        }

        [Fact]
        public async Task GetSceneDetail_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.GetDetail(1)).ReturnsAsync((SceneDetailDto?)null);

            var result = await _controller.GetSceneDetail(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Scene not found.", notFound.Value);
        }

        [Fact]
        public async Task GetSceneDetail_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.GetDetail(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.GetSceneDetail(1);

            Assert.IsType<BadRequestResult>(result);
        }
    }
}
