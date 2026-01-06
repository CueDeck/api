using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RegieMaster.Services.Interfaces;
using Shared;

namespace RegieMaster_API.Controllers
{
    /// <summary>
    /// Controller for all scene operations.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="SceneController"/> class.
    /// </remarks>
    /// <param name="service">The service used to manage <see cref="SceneDto"/> objects. This service provides the core business logic
    /// for scene-related operations.</param>
    /// <param name="logger">The logger instance used to log diagnostic and operational information for the controller.</param>
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/scenes")]
    public class SceneController(ISceneService service, ILogger<SceneController> logger) : ControllerBase
    {
        private readonly ISceneService _service = service;
        private readonly ILogger<SceneController> _logger = logger;

        // TODO: Implement related endpoints here
        [HttpGet("todo")]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult Todo()
        {
            return StatusCode(501, "Not implemented yet");
        }

    }
}
