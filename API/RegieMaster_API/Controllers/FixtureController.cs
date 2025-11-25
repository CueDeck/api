using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Shared;
using System.Net;
using StubbedDtoLib;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace RegieMaster_API.Controllers
{

    /// <summary>
    /// Controller for all fixture operations.
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/fixtures")]
    public class FixtureController : ControllerBase
    {
        private readonly IGenericRespository<FixtureDTO> _service;
        private readonly ILogger<FixtureController> _logger;


        /// <summary>
        /// Initializes a new instance of the <see cref="FixtureController"/> class.
        /// </summary>
        /// <param name="service">The service used to manage <see cref="FixtureDTO"/> objects. This service provides the core business logic
        /// for fixture-related operations.</param>
        /// <param name="logger">The logger instance used to log diagnostic and operational information for the controller.</param>
        public FixtureController(IGenericRespository<FixtureDTO> service, ILogger<FixtureController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves a paginated list of fixtures based on the specified criteria.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. The method
        /// supports pagination and filtering to efficiently retrieve fixtures. Ensure that the <paramref name="index"/>
        /// and <paramref name="count"/> parameters are within valid ranges to avoid errors.</remarks>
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
        [Authorize(Roles = "USER")]
        [Route("GET/fixture")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetFixtures([FromQuery] int index = 0, [FromQuery] int count = 10, [FromQuery] string crtiteria = "ById")
        {
            _logger.LogInformation("Fetching fixtures with index: {Index}, count: {Count}, criteria: {Criteria}", index, count, crtiteria);
            var result = await _service.GetAll(index, count);
            return Ok(result);
        }


        /// <summary>
        /// Inserts a new fixture into the system.
        /// </summary>
        /// <remarks>This method requires the caller to be authorized with the "USER" role. The fixture
        /// data is provided in the request body as a <see cref="FixtureDTO"/> object.</remarks>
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
        [Authorize(Roles = "USER")]
        [Route("POST/fixture")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostFixture([FromBody] FixtureDTO fixture)
        {
            _logger.LogInformation("Inserting new fixture: {@Fixture}", fixture);
            var result = await _service.Insert(fixture);
            if (result == null)
            {
                return BadRequest("Fixture ID must be 0 for new fixtures.");
            }
            return Created(nameof(PostFixture), result);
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
        [HttpPut]
        [Authorize(Roles = "USER")]
        [Route("PUT/fixture")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PutFixture([FromQuery] int id, [FromBody] FixtureDTO fixture)
        {
            _logger.LogInformation("Updating fixture with ID: {Id}, New Data: {@Fixture}", id, fixture);
            var result = await _service.Update(id, fixture);
            if (result == null)
            {
                return NotFound("Fixture not found.");
            }
            return Created(nameof(PutFixture), result);
        }

        /// <summary>
        /// Deletes a FixtureDTO object by its ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns> A OK response if the fixture is deleted; otherwise, a NotFound response.
        /// </returns>
        [HttpDelete]
        [Authorize(Roles = "USER")]
        [Route("DELETE/fixture")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteFixture([FromQuery] int id)
        {
            _logger.LogInformation("Deleting fixture with ID: {Id}", id);
            bool success = await _service.Delete(id);
            if (!success)
            {
                return NotFound("Fixture not found.");
            }
            return Ok();
        }
    }
}
