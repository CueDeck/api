using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Shared;

namespace RegieMaster_API.Controllers
{
    /// <summary>
    /// Controller for all spectacle operations.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="SpectacleController"/> class.
    /// </remarks>
    /// <param name="service">The service used to manage <see cref="SpectacleDto"/> objects. This service provides the core business logic
    /// for spectacle-related operations.</param>
    /// <param name="logger">The logger instance used to log diagnostic and operational information for the controller.</param>
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/spectacles")]
    public class SpectacleController(IGenericService<SpectacleDto, SpectacleDto> service, ILogger<SpectacleController> logger) : ControllerBase
    {
        private readonly IGenericService<SpectacleDto, SpectacleDto> _service = service;
        private readonly ILogger<SpectacleController> _logger = logger;

        // TODO: Implement related endpoints here
        [HttpGet("todo")]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult Todo()
        {
            return StatusCode(501, "Not implemented yet");
        }

    }
}
