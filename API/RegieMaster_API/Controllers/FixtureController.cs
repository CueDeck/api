using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Shared;
using Microsoft.AspNetCore.Authorization;
using RegieMaster.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;


namespace RegieMaster_API.Controllers
{
    /// <summary>
    /// Controller for all fixture operations.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="FixtureController"/> class.
    /// </remarks>
    /// <param name="service">The service used to manage <see cref="FixtureDto"/> objects. This service provides the core business logic
    /// for fixture-related operations.</param>
    /// <param name="logger">The logger instance used to log diagnostic and operational information for the controller.</param>
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/fixture")]
    [Authorize(Roles = "USER")]
    public class FixtureController(IFixtureService service, ILogger<FixtureController> logger) : ControllerBase
    {
        private readonly IFixtureService _service = service;
        private readonly ILogger<FixtureController> _logger = logger;

        /// <summary>
        /// Retrieves a paginated list of fixtures based on the specified criteria.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. The method
        /// supports pagination and filtering to efficiently retrieve fixtures. Ensure that the <paramref name="index"/>
        /// and <paramref name="count"/> parameters are within valid ranges to avoid errors.
        /// </remarks>
        /// <param name="id">Identifier of the user</param>
        /// <param name="index">The zero-based index of the first fixture to retrieve. Must be non-negative.</param>
        /// <param name="count">The maximum number of fixtures to retrieve. Must be greater than zero.</param>
        /// <param name="crtiteria">The criteria used to filter or sort the fixtures. Defaults to "ById".</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of fixtures if the operation is successful. Possible HTTP
        /// status codes include: <list type="bullet"> <item><description>200 OK: The fixtures were successfully
        /// retrieved.</description></item> <item><description>400 Bad Request: The request parameters are
        /// invalid.</description></item> <item><description>401 Unauthorized: The user is not authorized to access this
        /// endpoint.</description></item> <item><description>404 Not Found: No fixtures were found matching the
        /// specified criteria.</description></item> <item><description>500 Internal Server Error: An unexpected error
        /// occurred on the server.</description></item> </list></returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetFixtures([FromQuery] long id, [FromQuery] int index = 0, [FromQuery] int count = 10, [FromQuery] string crtiteria = "ById")
        {
            _logger.LogInformation("Fetching fixtures with index: {Index}, count: {Count}, criteria: {Criteria}", index, count, crtiteria);
            try
            {
                var result = await _service.GetAll(id, index, count);
                if (result == null || !result.Items.Any())
                {
                    return NotFound("No fixtures found matching the specified criteria.");
                }
                return Ok(result);
            } catch (ArgumentException)
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// Retrieves a specific fixture based on his identifier
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <param name="id">Identifier of the fixture</param>
        /// <returns>An <see cref="IActionResult"/> containing the fixture if the operation is successful.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetFixtureById(long id)
        {
            _logger.LogInformation("Fetching fixture with id: {id}", id);
            try
            {
                var result = await _service.GetById(id);
                if (result == null) return NotFound("Fixture not found.");
                return Ok(result);
            } catch (ArgumentException)
            {
                return BadRequest();
            }            
        }

        /// <summary>
        /// Inserts a new fixture into the system.
        /// </summary>
        /// <remarks>This method requires the caller to be authorized with the "USER" role. The fixture
        /// data is provided in the request body as a <see cref="FixtureDto"/> object.</remarks>
        /// <param name="userId"></param>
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
        public async Task<IActionResult> PostFixture([FromQuery] long? userId, [FromBody] FixtureDto fixture)
        {
            _logger.LogInformation("Inserting new fixture: {@Fixture}", fixture);
            try
            {
                var result = await _service.Insert(userId, fixture);
                if (result == null)
                {
                    return BadRequest("Fixture ID must be 0 for new fixtures.");
                }
                return CreatedAtAction(nameof(GetFixtures), new { id = result.Id }, result);
            } catch (ArgumentException)
            {
                return BadRequest();
            }            
        }


        /// <summary>
        /// Updates an existing fixture with the specified ID using the provided data.
        /// </summary>
        /// <remarks>This endpoint requires the user to have the "USER" role. The fixture data is provided
        /// in the request body,  and the fixture ID is specified as a query parameter.</remarks>
        /// <param name="id">The unique identifier of the fixture to update.</param>
        /// <param name="fixture">The updated data for the fixture.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation: <list type="bullet">
        /// <item><description><see cref="StatusCodes.Status201Created"/> if the fixture was successfully
        /// updated.</description></item> <item><description><see cref="StatusCodes.Status404NotFound"/> if no fixture
        /// with the specified ID was found.</description></item> <item><description><see
        /// cref="StatusCodes.Status401Unauthorized"/> if the user is not authorized to perform this
        /// operation.</description></item> <item><description><see cref="StatusCodes.Status500InternalServerError"/> if
        /// an unexpected error occurs.</description></item> </list></returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PutFixture(long id, [FromBody] FixtureDto fixture)
        {
            _logger.LogInformation("Updating fixture with ID: {Id}, New Data: {@Fixture}", id, fixture);
            try
            {
                var result = await _service.Update(id, fixture);
                if (result == null)
                {
                    return NotFound("Fixture not found.");
                }
                return Ok(result);
            }
            catch (ArgumentException)
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// Deletes a FixtureDto object by its ID.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <param name="id"></param>
        /// <returns> A OK response if the fixture is deleted; otherwise, a NotFound response.
        /// </returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteFixture(long id)
        {
            _logger.LogInformation("Deleting fixture with ID: {id}", id);
            try
            {
                bool success = await _service.Delete(id);
                if (!success)
                {
                    return NotFound("Fixture not found.");
                }
                return Ok();
            }
            catch (ArgumentException)
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// Retrieves all modes associated with a specific fixture.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <param name="fixtureId">The unique identifier of the fixture.</param>
        /// <returns>An <see cref="IActionResult"/> containing a list of modes for the specified fixture.</returns>
        /// <response code="200">Modes successfully retrieved.</response>
        /// <response code="404">Fixture with the specified ID was not found.</response>
        [HttpGet("{fixtureId}/modes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetModesForFixture(long fixtureId)
        {
            _logger.LogInformation("Fetching modes from fixtures with id : {fixtureId}", fixtureId);
            try
            {
                var fixture = await _service.GetById(fixtureId);
                if (fixture == null) return NotFound("Fixture not found.");
                return Ok(fixture.Elements);
            }
            catch (ArgumentException)
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// Returns the total number of fixtures registered in the system.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <returns>An <see cref="IActionResult"/> containing the fixture count.</returns>
        /// <response code="200">Count successfully retrieved.</response>
        [HttpGet("count")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetFixtureCount()
        {
            _logger.LogInformation("Fetching the number of fixtures registered");
            try
            {
                var count = await (_service as dynamic).GetCount();
                return Ok(count);
            }
            catch (ArgumentException)
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// Retrieves all fixtures used in a specific spectacle.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <param name="spectacleId">The unique identifier of the spectacle.</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of fixtures for the spectacle.</returns>
        /// <response code="200">Fixtures successfully retrieved.</response>
        [HttpGet("spectacle/{spectacleId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetFixturesBySpectacle(long spectacleId)
        {
            _logger.LogInformation("Fetching fixtures featured inside the spectacle with id : {id}", spectacleId);
            try
            {
                var fixtures = await (_service as dynamic).GetFixturesBySpectacle(spectacleId);
                return Ok(fixtures);
            }
            catch (ArgumentException)
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// Retrieves all fixtures used in a specific scene.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <param name="sceneId">The unique identifier of the scene.</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of fixtures for the scene.</returns>
        /// <response code="200">Fixtures successfully retrieved.</response>
        [HttpGet("scene/{sceneId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetFixturesByScene(long sceneId)
        {
            _logger.LogInformation("Fetching fixtures featured inside the scene with id : {id}", sceneId);
            try
            {
                var fixtures = await (_service as dynamic).GetFixturesByScene(sceneId);
                return Ok(fixtures);
            }
            catch (ArgumentException)
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// Retrieves all spectaclefixtures that are not currently used in the scene.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <returns>An <see cref="IActionResult"/> containing the list of unused fixtures.</returns>
        /// <response code="200">Unused fixtures successfully retrieved.</response>
        [HttpGet("unused/")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUnusedFixtures(long spectacleId, long sceneId)
        {
            _logger.LogInformation("Fetching fixtures unused inside a scene or a spectacle");
            try
            {
                var fixtures = await (_service as dynamic).GetUnusedFixtures(spectacleId, sceneId);
                return Ok(fixtures);
            }
            catch (ArgumentException)
            {
                return BadRequest();
            }
        }


        /// <summary>
        /// Retrieves the configurations associated with the specified fixture.
        /// </summary>
        /// <param name="fixtureId">The unique identifier of the fixture.</param>
        /// <returns>An IActionResult containing the fixture configurations if found; otherwise, a 404 Not Found response.</returns>
        [HttpGet("{fixtureId}/configurations")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> getConfigurationsForFixture(long fixtureId)
        {
            _logger.LogInformation("Fetching configurations from fixture with id : {fixtureId}", fixtureId);
            try
            {
                var result = await _service.GetConfig(fixtureId);
                return Ok(result);
            } catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Error fetching configurations for fixture with id : {fixtureId}", fixtureId);
                return NotFound();
            }
        }


        /// <summary>
        /// Updates configurations for a SpectacleFixture.
        /// </summary>
        [HttpPut("{fixtureId}/configurations")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateConfiguration(long fixtureId, [FromBody] IEnumerable<ChannelUpdateConfigDto> configs)
        {
            try
            {
                var result = await _service.UpdateConfigs(fixtureId, configs);
                if (result)
                {
                    return Ok();
                }

                return NotFound("Fixture or configurations not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating configurations for fixture with id : {fixtureId}", fixtureId);
                return StatusCode(StatusCodes.Status304NotModified, "An error occurred while updating configurations.");
            }
        }

        [HttpGet("channels/types")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public Task<IActionResult> GetChannelTypes()
        {
            try
            {
                var result = _service.GetChannelType();
                return Task.FromResult<IActionResult>(Ok(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching channel types");
                return Task.FromResult<IActionResult>(NotFound());
            }
        }

        [HttpPut("configurations/{fixtureSpectacleId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status304NotModified)]
        public async Task<IActionResult> UpdateSpectacleFixtureAddress(long fixtureSpectacleId, [FromBody] int address)
        {
            try
            {
                var result = await _service.UpdateAddress(fixtureSpectacleId, address);
                if (result)
                {
                    return Ok();
                }
                return NotFound("Spectacle fixture not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating address for spectacle fixture with id : {fixtureSpectacleId}", fixtureSpectacleId);
                return StatusCode(StatusCodes.Status304NotModified, "An error occurred while updating the address.");
            }
        }
    }
}
