using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using RegieMaster_API.Controllers;
using RegieMaster.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace UnitTest
{
    public class SequenceControllerTest
    {
        private readonly Mock<ISequenceService> _mockService;
        private readonly Mock<ILogger<SequenceController>> _mockLogger;
        private readonly SequenceController _controller;

        public SequenceControllerTest()
        {
            _mockService = new Mock<ISequenceService>();
            _mockLogger = new Mock<ILogger<SequenceController>>();
            _controller = new SequenceController(_mockService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetSequence_ReturnsOk_WhenServiceReturns()
        {
            var page = new Shared.PagingResult<SequenceDto> { Items = new List<SequenceDto> { new SequenceDto { Id = 1 } }, TotalCount = 1 };
            _mockService.Setup(s => s.GetAll(2, 0, 10)).ReturnsAsync(page);

            var result = await _controller.GetSequence(2, 0, 10, "ById");

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetSequenceById_ReturnsNotFound_WhenNull()
        {
            _mockService.Setup(s => s.GetById(5)).ReturnsAsync((SequenceDto)null);

            var result = await _controller.GetSequenceById(5);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetSequenceById_ReturnsOk_WhenFound()
        {
            _mockService.Setup(s => s.GetById(6)).ReturnsAsync(new SequenceDto { Id = 6 });

            var result = await _controller.GetSequenceById(6);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task PostSequence_ReturnsBadRequest_WhenServiceReturnsNull()
        {
            _mockService.Setup(s => s.Insert(null, It.IsAny<SequenceDto>())).ReturnsAsync((SequenceDto)null);

            var result = await _controller.PostSequence(null, new SequenceDto { Id = 1 });

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task PostSequence_ReturnsCreated_WhenInserted()
        {
            var dto = new SequenceDto { Id = 0, Name = "X" };
            var created = new SequenceDto { Id = 10, Name = "X" };
            _mockService.Setup(s => s.Insert(null, dto)).ReturnsAsync(created);

            var result = await _controller.PostSequence(null, dto);

            Assert.IsType<CreatedAtActionResult>(result);
        }

        [Fact]
        public async Task PutSequence_ReturnsNotFound_WhenServiceReturnsNull()
        {
            _mockService.Setup(s => s.Update(5, It.IsAny<SequenceDto>())).ReturnsAsync((SequenceDto)null);

            var result = await _controller.PutSequence(5, new SequenceDto());
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task PutSequence_ReturnsOk_WhenUpdated()
        {
            _mockService.Setup(s => s.Update(6, It.IsAny<SequenceDto>())).ReturnsAsync(new SequenceDto { Id = 6 });

            var result = await _controller.PutSequence(6, new SequenceDto());
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task DeleteSequence_ReturnsNotFound_WhenServiceFalse()
        {
            _mockService.Setup(s => s.Delete(3)).ReturnsAsync(false);

            var result = await _controller.DeleteSequence(3);
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteSequence_ReturnsOk_WhenServiceTrue()
        {
            _mockService.Setup(s => s.Delete(4)).ReturnsAsync(true);

            var result = await _controller.DeleteSequence(4);
            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task GetSequenceCount_ReturnsOk()
        {
            _mockService.Setup(s => s.GetCount(7)).ReturnsAsync(5);

            var result = await _controller.GetSequenceCount(7);
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task PostSceneToSequence_ReturnsCreated_WhenServiceSucceeds()
        {
            _mockService.Setup(s => s.AddSceneToSequence(2, 3)).ReturnsAsync(99L);

            var result = await _controller.PostSceneToSequence(2, 3);
            Assert.IsType<CreatedAtActionResult>(result);
        }

        [Fact]
        public async Task PostSceneToSequence_ReturnsBadRequest_OnInvalidData()
        {
            _mockService.Setup(s => s.AddSceneToSequence(2, 3)).ThrowsAsync(new InvalidDataException("err"));

            var result = await _controller.PostSceneToSequence(2, 3);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task DeleteSceneFromSequences_ReturnsNotFound_WhenFalse()
        {
            _mockService.Setup(s => s.RemoveSceneFromSequence(5)).ReturnsAsync(false);

            var result = await _controller.DeleteSceneFromSequences(5);
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteSceneFromSequences_ReturnsOk_WhenTrue()
        {
            _mockService.Setup(s => s.RemoveSceneFromSequence(6)).ReturnsAsync(true);

            var result = await _controller.DeleteSceneFromSequences(6);
            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task UpdateSequenceOrder_ReturnsOk_WhenSucceeds()
        {
            _mockService.Setup(s => s.UpdateSequenceOrder(1, It.IsAny<List<long>>())).Returns(Task.CompletedTask);

            var result = await _controller.UpdateSequenceOrder(1, new List<long> { 1, 2 });
            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task UpdateSequenceOrder_ReturnsBadRequest_OnInvalidData()
        {
            _mockService.Setup(s => s.UpdateSequenceOrder(1, It.IsAny<List<long>>())).ThrowsAsync(new InvalidDataException("bad"));

            var result = await _controller.UpdateSequenceOrder(1, new List<long> { 1 });
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GetSequence_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.GetAll(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.GetSequence(1, 0, 10, "ById");

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task GetSequenceById_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.GetById(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.GetSequenceById(5);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task PostSequence_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.Insert(It.IsAny<long?>(), It.IsAny<SequenceDto>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.PostSequence(null, new SequenceDto());

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task PutSequence_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.Update(It.IsAny<long>(), It.IsAny<SequenceDto>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.PutSequence(1, new SequenceDto());

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task DeleteSequence_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.Delete(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.DeleteSequence(1);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task GetSequenceCount_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.GetCount(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.GetSequenceCount(1);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task DeleteSceneFromSequences_ReturnsBadRequest_OnArgumentException()
        {
            _mockService.Setup(s => s.RemoveSceneFromSequence(It.IsAny<long>())).ThrowsAsync(new ArgumentException());

            var result = await _controller.DeleteSceneFromSequences(1);

            Assert.IsType<BadRequestResult>(result);
        }
    }
}
