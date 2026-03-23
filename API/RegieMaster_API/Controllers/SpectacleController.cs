using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RegieMaster.Services.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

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
    [Route("api/v{version:apiVersion}/spectacle")]
    [Authorize(Roles = "USER")]
    public class SpectacleController(ISpectacleService service, ILogger<SpectacleController> logger) : ControllerBase
    {
        private readonly ISpectacleService _service = service;
        private readonly ILogger<SpectacleController> _logger = logger;

        /// <summary>
        /// Retrieves a paginated list of spectacles based on the specified criteria.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. The method
        /// supports pagination and filtering to efficiently retrieve spectacles. Ensure that the <paramref name="index"/>
        /// and <paramref name="count"/> parameters are within valid ranges to avoid errors.
        /// </remarks>
        /// <param name="id">Identifier of the user</param>
        /// <param name="index">The zero-based index of the first spectacle to retrieve. Must be non-negative.</param>
        /// <param name="count">The maximum number of spectacles to retrieve. Must be greater than zero.</param>
        /// <param name="crtiteria">The criteria used to filter or sort the spectacles. Defaults to "ById".</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of fixtures if the operation is successful. Possible HTTP
        /// status codes include: <list type="bullet"> <item><description>200 OK: The spectacles were successfully
        /// retrieved.</description></item> <item><description>400 Bad Request: The request parameters are
        /// invalid.</description></item> <item><description>401 Unauthorized: The user is not authorized to access this
        /// endpoint.</description></item> <item><description>404 Not Found: No spectacles were found matching the
        /// specified criteria.</description></item> <item><description>500 Internal Server Error: An unexpected error
        /// occurred on the server.</description></item> </list></returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSpectacle([FromQuery] long id, [FromQuery] int index = 0, [FromQuery] int count = 10, [FromQuery] string crtiteria = "ById")
        {
            _logger.LogInformation("Fetching spectacles with index: {Index}, count: {Count}, criteria: {Criteria}", index, count, crtiteria);
            try
            {
                var result = await _service.GetAll(id, index, count);
                return Ok(result);
            } catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid parameters for GetSpectacle: index={Index}, count={Count}", index, count);
                return BadRequest();
            }
        }

        /// <summary>
        /// Returns the total number of spectacles registered in the system (alias route).
        /// </summary>
        /// <param name="idUser">Optional user id parameter</param>
        /// <returns>Count of spectacles</returns>
        // GET /spectacles/count
        [HttpGet("count")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSpectacleCount([FromQuery] long? idUser)
        {
            _logger.LogInformation("Fetching spectacle count (alias route).");
            try
            {
                var count = await _service.GetCount(idUser ?? 0);
                return Ok(count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching spectacle count.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while fetching the spectacle count.");
            }
        }

        /// <summary>
        /// Retrieves a specific spectacle based on his identifier
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <param name="id">Identifier of the fixture</param>
        /// <returns>An <see cref="IActionResult"/> containing the spectacle if the operation is successful.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSpectacleById(long id)
        {
            _logger.LogInformation("Fetching spectacle with id: {id}", id);
            try
            {
                var result = await _service.GetById(id);
                if (result == null) return NotFound("Spectacle not found.");
                return Ok(result);
            } catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid id parameter for GetSpectacleById: {Id}", id);
                return BadRequest();
            }
        }

        /// <summary>
        /// Inserts a new spectacle into the system.
        /// </summary>
        /// <remarks>This method requires the caller to be authorized with the "USER" role. The spectacle
        /// data is provided in the request body as a <see cref="SpectacleDto"/> object.</remarks>
        /// <param name="idUser"></param>
        /// <param name="spectacle">The spectacle data to be inserted. The <paramref name="spectacle"/> object must have an ID of 0 to indicate a
        /// new spectacle.</param>
        /// <returns>An <see cref="IActionResult"/> representing the result of the operation: <list type="bullet">
        /// <item><description><see cref="StatusCodes.Status201Created"/> if the spectacle is successfully
        /// created.</description></item> <item><description><see cref="StatusCodes.Status400BadRequest"/> if the
        /// spectacle ID is not 0.</description></item> <item><description><see cref="StatusCodes.Status401Unauthorized"/>
        /// if the user is not authorized to perform this action.</description></item> <item><description><see
        /// cref="StatusCodes.Status500InternalServerError"/> if an unexpected error occurs.</description></item>
        /// </list></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostSpectacle([FromQuery] long? idUser, [FromBody] SpectacleDto spectacle)
        {
            _logger.LogInformation("Inserting new spectacle: {@Spectacle}", spectacle);
            try
            {
                var result = await _service.Insert(idUser, spectacle);
                if (result == null) return BadRequest("Spectacle ID must be 0 for new spectacles.");
                return CreatedAtAction(nameof(GetSpectacleById), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid spectacle data for PostSpectacle: {@Spectacle}", spectacle);
                return BadRequest();
            }
        }

        /// <summary>
        /// Updates an existing spectacle with the specified ID using the provided data.
        /// </summary>
        /// <param name="id">Spectacle id</param>
        /// <param name="spectacle">Updated spectacle data</param>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSpectacle(long id, [FromBody] SpectacleDto spectacle)
        {
            _logger.LogInformation("Updating spectacle with ID: {Id}, New Data: {@Spectacle}", id, spectacle);
            try
            {
                var result = await _service.Update(id, spectacle);
                if (result == null)
                {
                    return NotFound("Spectacle not found.");
                }
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid spectacle data for PutSpectacle: ID={Id}, Data={@Spectacle}", id, spectacle);
                return BadRequest();
            }
        }

        /// <summary>
        /// Deletes a SpectacleDto object by its ID.
        /// </summary>
        /// <remarks>This endpoint requires the user to be authorized with the "USER" role. </remarks>
        /// <param name="id"></param>
        /// <returns> A OK response if the spectacle is deleted; otherwise, a NotFound response.
        /// </returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteSpectacle(long id)
        {
            _logger.LogInformation("Deleting spectacle with ID: {id}", id);
            try
            {
                bool success = await _service.Delete(id);
                if (!success)
                {
                    return NotFound("Spectacle not found.");
                }
                return Ok();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid id parameter for DeleteSpectacle: {Id}", id);
                return BadRequest();
            }
        }

        /// <summary>
        /// Adds a fixture to a spectacle. Accepts JSON body, form data or query parameters.
        /// </summary>
        /// <param name="idSpectacle">Spectacle id</param>
        /// <param name="idMode">mode id from query</param>
        /// <param name="address">address from query</param>
        [HttpPost("{idSpectacle}/fixture")]
        public async Task<IActionResult> PostFixtureToSpectacle(long idSpectacle, [FromQuery] long idMode, [FromQuery] int address)
        {
            _logger.LogInformation("Inserting new SpectacleFixture with idSpectacle: {idSpectacle}, idMode: {idMode}, address: {address}", idSpectacle, idMode, address);

            if (idMode == 0)
            {
                _logger.LogWarning("PostFixtureToSpectacle: missing idMode for spectacle {IdSpectacle}", idSpectacle);
                return BadRequest("Query parameter 'idMode' is required.");
            }

            try
            {
                var result = await _service.InsertSpectacleFixture(idSpectacle, idMode, address);
                return CreatedAtAction(nameof(GetSpectacleById), new { id = result.IdSpectacle }, result);
            }
            catch (InvalidDataException ex)
            {
                _logger.LogWarning(ex, "InsertSpectacleFixture failed for spectacle {IdSpectacle}", idSpectacle);
                return NotFound(ex.Message);
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Adresse is already use or can't be use");
                return UnprocessableEntity(ex.Message);
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inserting SpectacleFixture for spectacle {IdSpectacle}", idSpectacle);
                return BadRequest("Bad content.");
            }
        }

        /// <summary>
        /// Deletes a SpectacleFixture by id (alias route).
        /// </summary>
        /// <param name="idSpectacleFixture">Id of the spectacle fixture to delete</param>
        // DELETE /spectacles/fixture/{id}
        [HttpDelete("fixture/{idSpectacleFixture}")]
        public async Task<IActionResult> DeleteFixtureFromSpectacleById(long idSpectacleFixture)
        {
            _logger.LogInformation("Deleting SpectacleFixture with id: {idSpectacleFixture} (alias route)", idSpectacleFixture);
            try
            {
                bool success = await _service.DeleteSpectacleFixture(idSpectacleFixture);
                if (!success) return NotFound("SpectacleFixture not found.");
                return Ok();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid id parameter for DeleteFixtureFromSpectacleById: {IdSpectacleFixture}", idSpectacleFixture);
                return BadRequest();
            }
        }

        /// <summary>
        /// Updates the order of spectacle sequences. Accepts array or { orderedIds: [...] }.
        /// </summary>
        /// <param name="idSpectacle">Spectacle id</param>
        /// <param name="body">Json array or object containing orderedIds</param>
        [HttpPut("{idSpectacle}/order")]
        public async Task<IActionResult> UpdateSpectacleOrderByRoute(long idSpectacle, [FromBody] JsonElement body)
        {
            _logger.LogInformation("Updating spectacle order for spectacle with id: {idSpectacle} (alias route)", idSpectacle);
            try
            {
                List<long> orderedIds = new();

                JsonElement arrayElement;

                if (body.ValueKind == JsonValueKind.Array)
                {
                    arrayElement = body;
                }
                else if (body.ValueKind == JsonValueKind.Object && body.TryGetProperty("orderedIds", out var prop) && prop.ValueKind == JsonValueKind.Array)
                {
                    arrayElement = prop;
                }
                else
                {
                    return BadRequest("Expected JSON array or object with 'orderedIds' array.");
                }

                foreach (var el in arrayElement.EnumerateArray())
                {
                    long v;
                    if (el.ValueKind == JsonValueKind.Number && el.TryGetInt64(out v))
                    {
                        orderedIds.Add(v);
                        continue;
                    }

                    if (el.ValueKind == JsonValueKind.String)
                    {
                        var s = el.GetString();
                        if (!string.IsNullOrWhiteSpace(s) && long.TryParse(s.Trim(), out v))
                        {
                            orderedIds.Add(v);
                            continue;
                        }
                    }

                    return BadRequest("Array must contain only numbers or numeric strings.");
                }

                await _service.UpdateSpectacleOrder(idSpectacle, orderedIds);
                return Ok();
            }
            catch (InvalidDataException ex)
            {
                _logger.LogWarning(ex, "Invalid data when updating spectacle order for {IdSpectacle}", idSpectacle);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error when updating spectacle order for {IdSpectacle}", idSpectacle);
                return BadRequest("Bad content.");
            }
        }
    }
}
