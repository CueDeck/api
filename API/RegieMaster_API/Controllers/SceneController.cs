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

        /// <summary>
        /// Retrieves a paginated list of scenes based on the specified criteria.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. The method
        /// supports pagination and filtering to efficiently retrieve scenes. Ensure that the <paramref name="index"/>
        /// and <paramref name="count"/> parameters are within valid ranges to avoid errors.
        /// </remarks>
        /// <param name="id">Identifier of the user</param>
        /// <param name="index">The zero-based index of the first scene to retrieve. Must be non-negative.</param>
        /// <param name="count">The maximum number of scenes to retrieve. Must be greater than zero.</param>
        /// <param name="crtiteria">The criteria used to filter or sort the scenes. Defaults to "ById".</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of fixtures if the operation is successful. Possible HTTP
        /// status codes include: <list type="bullet"> <item><description>200 OK: The scenes were successfully
        /// retrieved.</description></item> <item><description>400 Bad Request: The request parameters are
        /// invalid.</description></item> <item><description>401 Unauthorized: The user is not authorized to access this
        /// endpoint.</description></item> <item><description>404 Not Found: No scenes were found matching the
        /// specified criteria.</description></item> <item><description>500 Internal Server Error: An unexpected error
        /// occurred on the server.</description></item> </list></returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetScene([FromQuery] long id, [FromQuery] int index = 0, [FromQuery] int count = 10, [FromQuery] string crtiteria = "ById")
        {
            _logger.LogInformation("Fetching scenes with index: {Index}, count: {Count}, criteria: {Criteria}", index, count, crtiteria);
            var result = await _service.GetAll(id, index, count);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a specific scene based on his identifier
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <param name="id">Identifier of the fixture</param>
        /// <returns>An <see cref="IActionResult"/> containing the scene if the operation is successful.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSceneById(long id)
        {
            _logger.LogInformation("Fetching scene with id: {id}", id);
            var result = await _service.GetById(id);
            if (result == null) return NotFound("Scene not found.");
            return Ok(result);
        }

        /// <summary>
        /// Inserts a new scene into the system.
        /// </summary>
        /// <remarks>This method requires the caller to be authorized with the "USER" role. The fixture
        /// data is provided in the request body as a <see cref="FixtureDto"/> object.</remarks>
        /// <param name="fixture">The fixture data to be inserted. The <paramref name="fixture"/> object must have an ID of 0 to indicate a
        /// new fixture.</param>
        /// <returns>An <see cref="IActionResult"/> representing the result of the operation: <list type="bullet">
        /// <item><description><see cref="StatusCodes.Status201Created"/> if the fixture is successfully
        /// created.</description></item> <item><description><see cref="StatusCodes.Status400BadRequest"/> if the
        /// fixture ID is not 0.</description></item> <item><description><see cref="StatusCodes.Status401Unauthorized"/>
        /// if the user is not authorized to perform this action.</description></item> <item><description><see
        /// cref="StatusCodes.Status500InternalServerError"/> if an unexpected error occurs.</description></item>
        /// </list></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostFixture([FromQuery] long? id,  [FromBody] SceneDto fixture)
        {
            _logger.LogInformation("Inserting new fixture: {@Fixture}", fixture);
            var result = await _service.Insert(id, fixture);
            if (result == null)
            {
                return BadRequest("Fixture ID must be 0 for new fixtures.");
            }
            return CreatedAtAction(nameof(GetFixtures), new { id = result.Id }, result);
        }

        // TODO: Implement related endpoints here
        [HttpGet("todo")]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult Todo()
        {
            return StatusCode(501, "Not implemented yet");
        }

    }
}
