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
    }
}
