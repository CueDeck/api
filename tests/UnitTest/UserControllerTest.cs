using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using Moq;
using RegieMaster.Services.Interfaces;
using RegieMaster_API.Controllers;
using Shared;
using Xunit;

namespace UnitTest
{
    public class UserControllerTest
    {
        private readonly Mock<IUserService> _mockService;
        private readonly Mock<ILogger<UserController>> _mockLogger;
        private readonly UserController _controller;

        public UserControllerTest()
        {
            _mockService = new Mock<IUserService>();
            _mockLogger = new Mock<ILogger<UserController>>();
            _controller = new UserController(_mockService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkResult_WithPagingResult()
        {
            var pagingResult = new PagingResult<UserDto>
            {
                Items = new List<UserDto> { new UserDto { Id = 1, UserName = "User1" } },
                TotalCount = 1
            };

            _mockService.Setup(s => s.GetAll(0, It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(pagingResult);


            var result = await _controller.GetAll(0, 10);


            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(pagingResult, okResult.Value);
        }

        [Fact]
        public async Task GetById_ReturnsOkResult_WhenFound()
        {
            var dto = new UserDto { Id = 1, UserName = "User1" };
            _mockService.Setup(s => s.GetById(1)).ReturnsAsync(dto);

            var result = await _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(dto, okResult.Value);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.GetById(1)).ReturnsAsync((UserDto?)null);

            var result = await _controller.GetById(1);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_ReturnsCreated_WhenSuccessful()
        {
            var input = new UserDto { Id = 0, UserName = "New" };
            var output = new UserDto { Id = 1, UserName = "New" };
            
            _mockService.Setup(s => s.Insert(null, input)).ReturnsAsync(output);

            var result = await _controller.Create(input);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal("GetById", createdResult.ActionName);
            Assert.Equal(output, createdResult.Value);
        }

        [Fact]
        public async Task Create_ReturnsBadRequest_WhenResultNull()
        {
            var input = new UserDto { Id = 0, UserName = "Fail" };
            _mockService.Setup(s => s.Insert(null, input)).ReturnsAsync((UserDto?)null);

            var result = await _controller.Create(input);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task Update_ReturnsOk_WhenSuccessful()
        {
            var dto = new UserDto { Id = 1, UserName = "Updated" };
            _mockService.Setup(s => s.Update(1, dto)).ReturnsAsync(dto);

            var result = await _controller.Update(1, dto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(dto, okResult.Value);
        }

        [Fact]
        public async Task Update_ReturnsNotFound_WhenResultNull()
        {
            var dto = new UserDto { Id = 1, UserName = "Updated" };
            _mockService.Setup(s => s.Update(1, dto)).ReturnsAsync((UserDto?)null);

            var result = await _controller.Update(1, dto);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNoContent_WhenSuccessful()
        {
            _mockService.Setup(s => s.Delete(1)).ReturnsAsync(true);

            var result = await _controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenFailure()
        {
            _mockService.Setup(s => s.Delete(1)).ReturnsAsync(false);

            var result = await _controller.Delete(1);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetAll_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.GetAll(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.GetAll(0, 10);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task GetById_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.GetById(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.GetById(1);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task Create_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.Insert(It.IsAny<long?>(), It.IsAny<UserDto>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.Create(new UserDto());

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task Update_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.Update(It.IsAny<long>(), It.IsAny<UserDto>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.Update(1, new UserDto());

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.Delete(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.Delete(1);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task AddServer_ReturnsBadRequest_OnException()
        {
            _mockService.Setup(s => s.AddServer(It.IsAny<string>(), It.IsAny<string>())).ThrowsAsync(new Exception("err"));

            var result = await _controller.AddServer("a@a", "url");

            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
