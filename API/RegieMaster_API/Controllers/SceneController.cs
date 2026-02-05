using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RegieMaster.Services.Interfaces;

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
    [Route("api/v{version:apiVersion}/scene")]
    [Authorize(Roles = "USER")]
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
        /// <param name="id">Identifier of the spectacle</param>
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
            try
            {
                var result = await _service.GetAll(id, index, count);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid request parameters for fetching scenes.");
                return BadRequest();
            }
        }

        /// <summary>
        /// Retrieves a specific scene based on his identifier
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <param name="id">Identifier of the scene</param>
        /// <returns>An <see cref="IActionResult"/> containing the scene if the operation is successful.</returns>
        [HttpGet("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSceneById(long id)
        {
            _logger.LogInformation("Fetching scene with id: {Id}", id);
            try
            {
                var result = await _service.GetById(id);
                if (result == null) return NotFound("Scene not found.");
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid request parameters for fetching scene by ID.");
                return BadRequest();
            }
        }

        /// <summary>
        /// Creates a new scene and associates it with the specified spectacle.
        /// </summary>
        /// <param name="idSpectacle">Optional spectacle ID to associate with the new scene.</param>
        /// <param name="scene">The scene data to create.</param>
        /// <returns>A 201 Created response with the created scene, or an error response if the request is invalid.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostScene([FromQuery] long? idSpectacle, [FromBody] SceneDto scene)
        {
            _logger.LogInformation("Inserting new scene: {@Scene}", scene);
            try
            {
                var result = await _service.Insert(idSpectacle, scene);
                if (result == null)
                {
                    return BadRequest("Scene ID must be 0 for new scenes.");
                }
                return CreatedAtAction(nameof(GetSceneById), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid request parameters for creating a new scene.");
                return BadRequest();
            }
        }

        /// <summary>
        /// Updates an existing scene with the specified ID using the provided scene data.
        /// </summary>
        /// <param name="id">The unique identifier of the scene to update.</param>
        /// <param name="scene">The updated scene data.</param>
        /// <returns>An IActionResult indicating the outcome of the update operation.</returns>
        [HttpPut("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PutScene(long id, [FromBody] SceneDto scene)
        {
            _logger.LogInformation("Updating scene with ID: {Id}, New Data: {@Scene}", id, scene);
            try
            {

                var result = await _service.Update(id, scene);
                if (result == null)
                {
                    return NotFound("Scene not found.");
                }
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid request parameters for updating scene with ID: {Id}", id);
                return BadRequest();
            }
        }

        /// <summary>
        /// Deletes a SceneDto object by its ID.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <param name="id"></param>
        /// <returns> A OK response if the scene is deleted; otherwise, a NotFound response.
        /// </returns>
        [HttpDelete("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteScene(long id)
        {
            _logger.LogInformation("Deleting scene with ID: {Id}", id);
            try
            {
                bool success = await _service.Delete(id);
                if (!success)
                {
                    return NotFound("Scene not found.");
                }
                return Ok();
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid request parameters for deleting scene with ID: {Id}", id);
                return BadRequest();
            }
        }

        /// <summary>
        /// Adds a fixture with a specified mode to a scene.
        /// </summary>
        /// <param name="sceneId">The ID of the scene to which the fixture will be added.</param>
        /// <param name="fixtureId">The ID of the fixture to add.</param>
        /// <param name="modeId">The ID of the mode to assign to the fixture.</param>
        /// <returns>An IActionResult indicating the result of the operation.</returns>
        [HttpPost("{sceneId:long}/fixtures")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddFixtureToScene(
            long sceneId,
            [FromQuery] long fixtureId,
            [FromQuery] long modeId)
        {
            _logger.LogInformation("Adding fixture {FixtureId} (mode {ModeId}) to scene {SceneId}", fixtureId, modeId, sceneId);
            try
            {
                var success = await _service.AddFixtureToScene(sceneId, fixtureId, modeId);
                if (!success) return NotFound("Scene or fixture not found, or already linked.");

                return Ok();
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid request parameters for adding fixture {FixtureId} to scene {SceneId}", fixtureId, sceneId);
                return BadRequest();
            }
        }

        /// <summary>
        /// Removes a fixture from a scene by their respective IDs.
        /// </summary>
        /// <param name="sceneId">The ID of the scene.</param>
        /// <param name="fixtureId">The ID of the fixture to remove.</param>
        /// <returns>Returns 200 OK if the fixture was removed; returns 404 Not Found if the scene or fixture does not exist or
        /// is not linked.</returns>
        [HttpDelete("{sceneId:long}/fixtures/{fixtureId:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveFixtureFromScene(long sceneId, long fixtureId)
        {
            _logger.LogInformation("Removing fixture {FixtureId} from scene {SceneId}", fixtureId, sceneId);
            try
            {
                var success = await _service.RemoveFixtureFromScene(sceneId, fixtureId);
                if (!success) return NotFound("Scene or fixture not found, or not linked.");

                return Ok();
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid request parameters for removing fixture {FixtureId} from scene {SceneId}", fixtureId, sceneId);
                return BadRequest();
            }
        }

        /// <summary>
        /// Updates the channel configurations for the specified scene.
        /// </summary>
        /// <param name="sceneId">The unique identifier of the scene to update.</param>
        /// <param name="configs">A collection of channel configuration updates to apply.</param>
        /// <returns>Returns 200 OK if the update is successful; returns 404 Not Found if the scene does not exist.</returns>
        [HttpPut("{sceneId:long}/channels")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateChannels(long sceneId, [FromBody] IEnumerable<ChannelUpdateConfigDto> configs)
        {
            _logger.LogInformation("Updating channels for scene {SceneId}", sceneId);
            try
            {
                var success = await _service.UpdateChannels(sceneId, configs);
                if (!success) return NotFound("Scene not found.");

                return Ok();
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid request parameters for updating channels of scene {SceneId}", sceneId);
                return BadRequest();
            }
        }

        /// <summary>
        /// Returns the count of items associated with the specified spectacle.
        /// </summary>
        /// <param name="spectacleId">The unique identifier of the spectacle.</param>
        /// <returns>An HTTP 200 response containing the count.</returns>
        [HttpGet("count")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCountBySpectacle([FromQuery] long spectacleId)
        {
            try
            {
                var count = await _service.GetCountBySpectacle(spectacleId);
                return Ok(count);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid request parameters for getting scene count for spectacle {SpectacleId}", spectacleId);
                return BadRequest();
            }
        }

        /// <summary>
        /// Retrieves a paginated list of scenes associated with the specified sequence.
        /// </summary>
        /// <param name="sequenceId">The unique identifier of the sequence.</param>
        /// <param name="index">The zero-based index of the first scene to retrieve.</param>
        /// <param name="count">The maximum number of scenes to return.</param>
        /// <returns>An IActionResult containing the list of scenes.</returns>
        [HttpGet("sequence/{sequenceId:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetScenesBySequence(long sequenceId, [FromQuery] int index = 0, [FromQuery] int count = 10)
        {
            try
            {

                var result = await _service.GetBySequence(sequenceId, index, count);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid request parameters for getting scenes by sequence {SequenceId}", sequenceId);
                return BadRequest();
            }
        }

        /// <summary>
        /// Retrieves detailed information for a scene by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the scene.</param>
        /// <returns>An IActionResult containing the scene details if found; otherwise, a 404 Not Found response.</returns>
        [HttpGet("{id:long}/detail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSceneDetail(long id)
        {
            try
            {
                var result = await _service.GetDetail(id);
                if (result == null) return NotFound("Scene not found.");
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid request parameters for getting scene detail for scene {SceneId}", id);
                return BadRequest();
            }
        }

    }
}
