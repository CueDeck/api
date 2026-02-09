using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using RegieMaster_API.Controllers;
using Shared;
using Xunit;

namespace UnitTest
{
    public class SpectacleControllerTest
    {
        private readonly Mock<IGenericService<SpectacleDto, SpectacleDto>> _mockService;
        private readonly Mock<ILogger<SpectacleController>> _mockLogger;
        private readonly SpectacleController _controller;

        public SpectacleControllerTest()
        {
            _mockService = new Mock<IGenericService<SpectacleDto, SpectacleDto>>();
            _mockLogger = new Mock<ILogger<SpectacleController>>();
            //_controller = new SpectacleController(_mockService.Object, _mockLogger.Object);
        }
    }
}
